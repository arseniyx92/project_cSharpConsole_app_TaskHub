using TaskHub.Models;
using TaskHub.Services;

namespace TaskHub.Utils;

// generic фильтрация коллекций (делегаты + generics)
public static class TaskFilter
{
    // фильтрация любой коллекции через делегат
    public static List<T> FilterCollection<T>(IEnumerable<T> collection, FilterPredicate<T> predicate)
    {
        var result = new List<T>();
        foreach (var item in collection)
        {
            if (predicate(item))
                result.Add(item);
        }
        return result;
    }

    // фильтр по названию (без учета регистра)
    public static FilterPredicate<TaskItem> ByTitle(string searchTerm)
    {
        return task => task.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase);
    }

    // фильтр по статусу
    public static FilterPredicate<TaskItem> ByStatus(TaskItemStatus status)
    {
        return task => task.Status == status;
    }

    // фильтр по приоритету
    public static FilterPredicate<TaskItem> ByPriority(TaskPriority priority)
    {
        return task => task.Priority == priority;
    }

    // готовые фильтры
    public static readonly FilterPredicate<TaskItem> Overdue =
        task => task.IsOverdue;

    public static readonly FilterPredicate<TaskItem> Completed =
        task => task.Status == TaskItemStatus.Done;

    public static readonly FilterPredicate<TaskItem> NotCompleted =
        task => task.Status != TaskItemStatus.Done;

    public static readonly FilterPredicate<TaskItem> HighPriority =
        task => task.Priority == TaskPriority.High;

    // generic группировка по ключу (возвращает Dictionary)
    public static Dictionary<TKey, List<T>> GroupBy<T, TKey>(
        IEnumerable<T> collection,
        Func<T, TKey> keySelector) where TKey : notnull
    {
        var result = new Dictionary<TKey, List<T>>();
        foreach (var item in collection)
        {
            var key = keySelector(item);
            if (!result.ContainsKey(key))
                result[key] = new List<T>();
            result[key].Add(item);
        }
        return result;
    }
}
