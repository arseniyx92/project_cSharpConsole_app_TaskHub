using TaskHub.Models;

namespace TaskHub.Utils;

// вспомогательные методы для консоли
public static class ConsoleHelper
{
    public static void PrintHeader(string title)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(Environment.NewLine + new string('=', 40));
        Console.WriteLine("  " + title);
        Console.WriteLine(new string('=', 40));
        Console.ResetColor();
    }

    public static void PrintSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Ошибка: " + message);
        Console.ResetColor();
    }

    public static void PrintWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    // ввод строки с проверкой
    public static string ReadString(string prompt, bool allowEmpty = false)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (!string.IsNullOrEmpty(input) || allowEmpty)
                return input ?? string.Empty;

            PrintError("Ввод не может быть пустым.");
        }
    }

    // ввод числа с границами
    public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine()?.Trim(), out int result) && result >= min && result <= max)
                return result;

            PrintError($"Введите число от {min} до {max}.");
        }
    }

    // ввод даты
    public static DateTime ReadDateTime(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (DateTime.TryParse(input, out DateTime result))
                return result;

            PrintError("Неверный формат. Пример: 25.12.2025 18:00");
        }
    }

    // ввод приоритета
    public static TaskPriority ReadPriority(string prompt = "Приоритет (0-Low, 1-Medium, 2-High): ")
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (int.TryParse(input, out int num) && Enum.IsDefined(typeof(TaskPriority), num))
                return (TaskPriority)num;

            if (Enum.TryParse<TaskPriority>(input, true, out var priority))
                return priority;

            PrintError("Введите 0 (Low), 1 (Medium) или 2 (High).");
        }
    }

    // ввод статуса
    public static TaskItemStatus ReadStatus(string prompt = "Статус (0-New, 1-InProgress, 2-Done): ")
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (int.TryParse(input, out int num) && Enum.IsDefined(typeof(TaskItemStatus), num))
                return (TaskItemStatus)num;

            if (Enum.TryParse<TaskItemStatus>(input, true, out var status))
                return status;

            PrintError("Введите 0 (New), 1 (InProgress) или 2 (Done).");
        }
    }

    // главное меню
    public static void ShowMainMenu()
    {
        Console.WriteLine(Environment.NewLine + "======== TaskHub - Меню ========");
        Console.WriteLine("  1. Создать задачу");
        Console.WriteLine("  2. Просмотр задач");
        Console.WriteLine("  3. Редактировать задачу");
        Console.WriteLine("  4. Удалить задачу");
        Console.WriteLine("  5. Поиск задач");
        Console.WriteLine("  6. Статистика");
        Console.WriteLine("  7. Сохранить в файл");
        Console.WriteLine("  8. Загрузить из файла");
        Console.WriteLine("  0. Выход");
        Console.WriteLine("================================");
    }

    public static void ShowViewSubMenu()
    {
        Console.WriteLine(Environment.NewLine + "  -- Просмотр задач --");
        Console.WriteLine("  1. Все задачи");
        Console.WriteLine("  2. Выполненные");
        Console.WriteLine("  3. Невыполненные");
        Console.WriteLine("  4. С высоким приоритетом");
        Console.WriteLine("  0. Назад");
    }

    public static void ShowSearchSubMenu()
    {
        Console.WriteLine(Environment.NewLine + "  -- Поиск задач --");
        Console.WriteLine("  1. По названию");
        Console.WriteLine("  2. По статусу");
        Console.WriteLine("  3. По приоритету");
        Console.WriteLine("  0. Назад");
    }

    // вывод списка задач
    public static void DisplayTasks(List<TaskItem> tasks, string title)
    {
        PrintHeader(title);

        if (tasks.Count == 0)
        {
            PrintWarning("Задачи не найдены.");
            return;
        }

        foreach (var task in tasks)
        {
            Console.WriteLine(task.ToDetailedString());
        }

        Console.WriteLine(Environment.NewLine + $"  Итого: {tasks.Count}");
    }
}
