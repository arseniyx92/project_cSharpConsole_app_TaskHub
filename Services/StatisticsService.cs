using TaskHub.Models;

namespace TaskHub.Services;

// делегат для подсчёта статистики
public delegate int StatCalculator(List<TaskItem> tasks);

// статический класс статистики (static + делегаты)
public static class StatisticsService
{
    // делегаты для разных метрик
    public static readonly StatCalculator TotalCount = tasks => tasks.Count;

    public static readonly StatCalculator DoneCount = tasks =>
        tasks.Count(t => t.Status == TaskItemStatus.Done);

    public static readonly StatCalculator OverdueCount = tasks =>
        tasks.Count(t => t.IsOverdue);

    // стата по приоритетам
    public static Dictionary<TaskPriority, int> GetPriorityStats(List<TaskItem> tasks)
    {
        var stats = new Dictionary<TaskPriority, int>();
        foreach (TaskPriority priority in Enum.GetValues<TaskPriority>())
        {
            stats[priority] = tasks.Count(t => t.Priority == priority);
        }
        return stats;
    }

    // стата по статусам
    public static Dictionary<TaskItemStatus, int> GetStatusStats(List<TaskItem> tasks)
    {
        var stats = new Dictionary<TaskItemStatus, int>();
        foreach (TaskItemStatus status in Enum.GetValues<TaskItemStatus>())
        {
            stats[status] = tasks.Count(t => t.Status == status);
        }
        return stats;
    }

    // вывод статистики в консоль
    public static void DisplayStatistics(List<TaskItem> tasks)
    {
        Console.WriteLine(Environment.NewLine + "========= СТАТИСТИКА ЗАДАЧ =========");
        Console.WriteLine($"  Всего задач:       {TotalCount(tasks)}");
        Console.WriteLine($"  Выполненных:       {DoneCount(tasks)}");
        Console.WriteLine($"  Просроченных:      {OverdueCount(tasks)}");
        Console.WriteLine("------------------------------------");
        Console.WriteLine("  По приоритетам:");

        var priorityStats = GetPriorityStats(tasks);
        foreach (var kvp in priorityStats)
        {
            Console.WriteLine($"    {kvp.Key,-10}  {kvp.Value}");
        }

        Console.WriteLine("------------------------------------");
        Console.WriteLine("  По статусам:");

        var statusStats = GetStatusStats(tasks);
        foreach (var kvp in statusStats)
        {
            Console.WriteLine($"    {kvp.Key,-12}  {kvp.Value}");
        }

        Console.WriteLine("====================================");
    }
}
