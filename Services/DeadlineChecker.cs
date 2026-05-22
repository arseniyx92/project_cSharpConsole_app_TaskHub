using TaskHub.Models;

namespace TaskHub.Services;

// фоновая проверка дедлайнов (многопоточность через Task.Run)
public class DeadlineChecker : IDisposable
{
    private readonly TaskRepository _repository;
    private CancellationTokenSource? _cts;
    private Task? _backgroundTask;
    private bool _disposed = false;
    private readonly int _checkIntervalSeconds;

    public event TaskEventHandler? OnOverdueTaskFound;

    public DeadlineChecker(TaskRepository repository, int checkIntervalSeconds = 30)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _checkIntervalSeconds = checkIntervalSeconds;
    }

    // запуск фоновой проверки
    public void Start()
    {
        if (_backgroundTask != null && !_backgroundTask.IsCompleted)
        {
            Console.WriteLine("Фоновая проверка уже запущена.");
            return;
        }

        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        _backgroundTask = Task.Run(async () =>
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(_checkIntervalSeconds * 1000, token);
                    CheckDeadlines();
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    OnOverdueTaskFound?.Invoke($"Ошибка в фоновой проверке: {ex.Message}");
                }
            }
        }, token);

        Console.WriteLine($"Фоновая проверка дедлайнов запущена (интервал: {_checkIntervalSeconds} сек.)");
    }

    public void Stop()
    {
        if (_cts != null)
        {
            _cts.Cancel();
            try
            {
                _backgroundTask?.Wait(TimeSpan.FromSeconds(3));
            }
            catch (AggregateException) { }

            _cts.Dispose();
            _cts = null;
            Console.WriteLine("Фоновая проверка остановлена.");
        }
    }

    private void CheckDeadlines()
    {
        try
        {
            var overdueTasks = _repository.Filter(t => t.IsOverdue);

            if (overdueTasks.Count > 0)
            {
                var saved = Console.ForegroundColor;
                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine(
                    Environment.NewLine +
                    $"[Проверка {DateTime.Now:HH:mm:ss}] Просроченных задач: {overdueTasks.Count}");

                foreach (var task in overdueTasks)
                {
                    string msg = $"  ! \"{task.Title}\" - дедлайн был {task.Deadline:dd.MM.yyyy HH:mm}";
                    Console.WriteLine(msg);
                    OnOverdueTaskFound?.Invoke(msg);
                }

                Console.ForegroundColor = saved;
                Console.Write(Environment.NewLine + "Выберите действие: ");
            }
        }
        catch (ObjectDisposedException)
        {
            // репозиторий уже освобожден, ничего не делаем
        }
    }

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
                Stop();
            _disposed = true;
        }
    }

    ~DeadlineChecker()
    {
        Dispose(false);
    }
}
