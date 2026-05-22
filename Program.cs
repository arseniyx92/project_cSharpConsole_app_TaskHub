using TaskHub.Models;
using TaskHub.Services;
using TaskHub.Utils;

namespace TaskHub;

class Program
{
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine(Environment.NewLine + "  Добро пожаловать в TaskHub!");
        Console.WriteLine("  Менеджер задач v1.0" + Environment.NewLine);

        // using - для автоматического Dispose
        using var repository = new TaskRepository();
        using var deadlineChecker = new DeadlineChecker(repository, checkIntervalSeconds: 30);

        // подписка на события через делегат
        repository.OnTaskChanged += message =>
        {
            ConsoleHelper.PrintSuccess(message);
        };

        deadlineChecker.OnOverdueTaskFound += message =>
        {
            // тут можно логировать в файл если надо
        };

        // пробуем загрузить задачи из файла при запуске
        try
        {
            if (FileService.FileExists())
            {
                var loadedTasks = await FileService.LoadTasksAsync();
                repository.LoadFromList(loadedTasks);
            }
        }
        catch (Exception ex)
        {
            ConsoleHelper.PrintError($"Не удалось загрузить: {ex.Message}");
        }

        // запуск фоновой проверки (многопоточность)
        deadlineChecker.Start();

        bool running = true;
        while (running)
        {
            ConsoleHelper.ShowMainMenu();
            int choice = ConsoleHelper.ReadInt("Выберите действие: ", 0, 8);

            try
            {
                switch (choice)
                {
                    case 1:
                        CreateTask(repository);
                        break;
                    case 2:
                        ViewTasks(repository);
                        break;
                    case 3:
                        EditTask(repository);
                        break;
                    case 4:
                        DeleteTask(repository);
                        break;
                    case 5:
                        SearchTasks(repository);
                        break;
                    case 6:
                        ShowStatistics(repository);
                        break;
                    case 7:
                        await SaveToFileAsync(repository);
                        break;
                    case 8:
                        await LoadFromFileAsync(repository);
                        break;
                    case 0:
                        running = false;
                        Console.Write("Сохранить задачи перед выходом? (д/н): ");
                        string? answer = Console.ReadLine()?.Trim().ToLower();
                        if (answer == "д" || answer == "y" || answer == "да")
                        {
                            await SaveToFileAsync(repository);
                        }
                        Console.WriteLine(Environment.NewLine + "До свидания!");
                        break;
                }
            }
            catch (KeyNotFoundException ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            catch (FormatException ex)
            {
                ConsoleHelper.PrintError("Ошибка формата: " + ex.Message);
            }
            catch (IOException ex)
            {
                ConsoleHelper.PrintError("Ошибка ввода-вывода: " + ex.Message);
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError("Что-то пошло не так: " + ex.Message);
            }
        }
    }

    // создание задачи
    static void CreateTask(TaskRepository repository)
    {
        ConsoleHelper.PrintHeader("Создание задачи");

        string title = ConsoleHelper.ReadString("Название: ");
        string description = ConsoleHelper.ReadString("Описание: ");
        TaskPriority priority = ConsoleHelper.ReadPriority();
        DateTime deadline = ConsoleHelper.ReadDateTime("Дедлайн (дд.мм.гггг чч:мм): ");
        TaskItemStatus status = ConsoleHelper.ReadStatus();

        var task = new TaskItem
        {
            Title = title,
            Description = description,
            Priority = priority,
            Deadline = deadline,
            Status = status,
            CreatedAt = DateTime.Now
        };

        repository.Add(task);
    }

    // просмотр задач
    static void ViewTasks(TaskRepository repository)
    {
        ConsoleHelper.ShowViewSubMenu();
        int choice = ConsoleHelper.ReadInt("Выберите: ", 0, 4);

        switch (choice)
        {
            case 1:
                ConsoleHelper.DisplayTasks(repository.GetAll(), "Все задачи");
                break;
            case 2:
                var done = repository.Filter(TaskFilter.Completed);
                ConsoleHelper.DisplayTasks(done, "Выполненные задачи");
                break;
            case 3:
                var notDone = repository.Filter(TaskFilter.NotCompleted);
                ConsoleHelper.DisplayTasks(notDone, "Невыполненные задачи");
                break;
            case 4:
                var highPr = repository.Filter(TaskFilter.HighPriority);
                ConsoleHelper.DisplayTasks(highPr, "Задачи с высоким приоритетом");
                break;
            case 0:
                break;
        }
    }

    // редактирование
    static void EditTask(TaskRepository repository)
    {
        ConsoleHelper.PrintHeader("Редактирование задачи");

        if (repository.Count == 0)
        {
            ConsoleHelper.PrintWarning("Нет задач.");
            return;
        }

        var allTasks = repository.GetAll();
        foreach (var t in allTasks)
            Console.WriteLine(t);

        int id = ConsoleHelper.ReadInt(Environment.NewLine + "ID задачи: ", 1);
        var task = repository.GetById(id);

        if (task == null)
        {
            ConsoleHelper.PrintError($"Задача с ID={id} не найдена.");
            return;
        }

        Console.WriteLine(task.ToDetailedString());
        Console.WriteLine("Пустой ввод = оставить как есть." + Environment.NewLine);

        Console.Write($"Название [{task.Title}]: ");
        string? newTitle = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(newTitle))
            task.Title = newTitle;

        Console.Write($"Описание [{task.Description}]: ");
        string? newDesc = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(newDesc))
            task.Description = newDesc;

        Console.Write($"Приоритет [{task.Priority}] (0-Low, 1-Medium, 2-High): ");
        string? prInput = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(prInput))
        {
            if (int.TryParse(prInput, out int prNum) && Enum.IsDefined(typeof(TaskPriority), prNum))
                task.Priority = (TaskPriority)prNum;
            else if (Enum.TryParse<TaskPriority>(prInput, true, out var pr))
                task.Priority = pr;
        }

        Console.Write($"Статус [{task.Status}] (0-New, 1-InProgress, 2-Done): ");
        string? stInput = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(stInput))
        {
            if (int.TryParse(stInput, out int stNum) && Enum.IsDefined(typeof(TaskItemStatus), stNum))
                task.Status = (TaskItemStatus)stNum;
            else if (Enum.TryParse<TaskItemStatus>(stInput, true, out var st))
                task.Status = st;
        }

        repository.Update(task);
    }

    // удаление
    static void DeleteTask(TaskRepository repository)
    {
        ConsoleHelper.PrintHeader("Удаление задачи");

        if (repository.Count == 0)
        {
            ConsoleHelper.PrintWarning("Нет задач.");
            return;
        }

        var allTasks = repository.GetAll();
        foreach (var t in allTasks)
            Console.WriteLine(t);

        int id = ConsoleHelper.ReadInt(Environment.NewLine + "ID задачи: ", 1);

        Console.Write("Точно удалить? (д/н): ");
        string? confirm = Console.ReadLine()?.Trim().ToLower();
        if (confirm == "д" || confirm == "y" || confirm == "да")
        {
            repository.Remove(id);
        }
        else
        {
            ConsoleHelper.PrintWarning("Отменено.");
        }
    }

    // поиск
    static void SearchTasks(TaskRepository repository)
    {
        ConsoleHelper.ShowSearchSubMenu();
        int choice = ConsoleHelper.ReadInt("Выберите: ", 0, 3);

        switch (choice)
        {
            case 1:
                string term = ConsoleHelper.ReadString("Поиск по названию: ");
                var byTitle = TaskFilter.FilterCollection(
                    repository.GetAll(),
                    TaskFilter.ByTitle(term));
                ConsoleHelper.DisplayTasks(byTitle, "Результаты: \"" + term + "\"");
                break;

            case 2:
                TaskItemStatus status = ConsoleHelper.ReadStatus("Статус (0-New, 1-InProgress, 2-Done): ");
                var byStatus = repository.Filter(TaskFilter.ByStatus(status));
                ConsoleHelper.DisplayTasks(byStatus, "Задачи со статусом " + status);
                break;

            case 3:
                TaskPriority priority = ConsoleHelper.ReadPriority("Приоритет (0-Low, 1-Medium, 2-High): ");
                var byPriority = repository.Filter(TaskFilter.ByPriority(priority));
                ConsoleHelper.DisplayTasks(byPriority, "Задачи с приоритетом " + priority);
                break;

            case 0:
                break;
        }
    }

    // статистика
    static void ShowStatistics(TaskRepository repository)
    {
        var tasks = repository.GetAll();

        if (tasks.Count == 0)
        {
            ConsoleHelper.PrintWarning("Нет задач для статистики.");
            return;
        }

        StatisticsService.DisplayStatistics(tasks);

        // группировка через generic метод
        var grouped = TaskFilter.GroupBy(tasks, t => t.Priority);
        Console.WriteLine(Environment.NewLine + "  Группировка по приоритету:");
        foreach (var group in grouped)
        {
            Console.WriteLine(Environment.NewLine + $"  [{group.Key}] - {group.Value.Count} шт:");
            foreach (var task in group.Value)
                Console.WriteLine("    " + task);
        }
    }

    // сохранение (async)
    static async Task SaveToFileAsync(TaskRepository repository)
    {
        ConsoleHelper.PrintHeader("Сохранение");
        await FileService.SaveTasksAsync(repository.GetAll());
    }

    // загрузка (async)
    static async Task LoadFromFileAsync(TaskRepository repository)
    {
        ConsoleHelper.PrintHeader("Загрузка из файла");
        var tasks = await FileService.LoadTasksAsync();
        repository.LoadFromList(tasks);
    }
}
