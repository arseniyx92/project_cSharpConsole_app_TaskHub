using TaskHub.Models;

namespace TaskHub.Services;

// делегат для фильтрации
public delegate bool FilterPredicate<T>(T item);

// делегат для уведомлений
public delegate void TaskEventHandler(string message);

// generic интерфейс репозитория
public interface IRepository<T> : IDisposable where T : class
{
    void Add(T item);
    void Remove(int id);
    T? GetById(int id);
    List<T> GetAll();
    List<T> Filter(FilterPredicate<T> predicate);
    int Count { get; }
}

// репозиторий задач (IDisposable + коллекции + делегаты)
public class TaskRepository : IRepository<TaskItem>
{
    private readonly List<TaskItem> _tasks = new();
    private readonly Dictionary<int, TaskItem> _taskIndex = new(); // для быстрого поиска по id
    private int _nextId = 1;
    private bool _disposed = false;

    // событие при изменениях
    public event TaskEventHandler? OnTaskChanged;

    public int Count => _tasks.Count;

    public void Add(TaskItem task)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(task);

        task.Id = _nextId++;
        _tasks.Add(task);
        _taskIndex[task.Id] = task;

        OnTaskChanged?.Invoke($"Задача \"{task.Title}\" (ID={task.Id}) добавлена.");
    }

    public void Remove(int id)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        var task = GetById(id)
            ?? throw new KeyNotFoundException($"Задача с ID={id} не найдена.");

        _tasks.Remove(task);
        _taskIndex.Remove(id);

        OnTaskChanged?.Invoke($"Задача \"{task.Title}\" (ID={id}) удалена.");
    }

    public TaskItem? GetById(int id)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _taskIndex.TryGetValue(id, out var task);
        return task;
    }

    public List<TaskItem> GetAll()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        return new List<TaskItem>(_tasks);
    }

    // фильтрация через делегат
    public List<TaskItem> Filter(FilterPredicate<TaskItem> predicate)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(predicate);

        var result = new List<TaskItem>();
        foreach (var task in _tasks)
        {
            if (predicate(task))
                result.Add(task);
        }
        return result;
    }

    public void Update(TaskItem task)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        OnTaskChanged?.Invoke($"Задача \"{task.Title}\" (ID={task.Id}) обновлена.");
    }

    // загрузка задач из списка (используется при чтении файла)
    public void LoadFromList(List<TaskItem> tasks)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        _tasks.Clear();
        _taskIndex.Clear();
        _nextId = 1;

        foreach (var task in tasks)
        {
            _tasks.Add(task);
            _taskIndex[task.Id] = task;
            if (task.Id >= _nextId)
                _nextId = task.Id + 1;
        }

        OnTaskChanged?.Invoke($"Загружено {tasks.Count} задач из файла.");
    }

    // IDisposable
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _tasks.Clear();
                _taskIndex.Clear();
            }
            _disposed = true;
        }
    }

    ~TaskRepository()
    {
        Dispose(false);
    }
}
