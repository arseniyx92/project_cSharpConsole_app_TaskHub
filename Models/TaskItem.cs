using System.Text.Json.Serialization;

namespace TaskHub.Models;

// класс задачи
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public DateTime Deadline { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public TaskItemStatus Status { get; set; } = TaskItemStatus.New;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // проверка просрочки
    public bool IsOverdue => Status != TaskItemStatus.Done && DateTime.Now > Deadline;

    public override string ToString()
    {
        string overdueMarker = IsOverdue ? " [ПРОСРОЧЕНА]" : "";
        return $"[{Id}] {Title} | Приоритет: {Priority} | Статус: {Status} | " +
               $"Дедлайн: {Deadline:dd.MM.yyyy HH:mm}{overdueMarker}";
    }

    // подробный вывод задачи
    public string ToDetailedString()
    {
        string overdueMarker = IsOverdue
            ? Environment.NewLine + "  ЗАДАЧА ПРОСРОЧЕНА!"
            : "";

        return string.Join(Environment.NewLine, new[]
        {
            "  -------------------------------------------",
            $"  | ID:          {Id}",
            $"  | Название:    {Title}",
            $"  | Описание:    {Description}",
            $"  | Приоритет:   {Priority}",
            $"  | Статус:      {Status}",
            $"  | Дедлайн:     {Deadline:dd.MM.yyyy HH:mm}",
            $"  | Создана:     {CreatedAt:dd.MM.yyyy HH:mm}",
            "  -------------------------------------------" + overdueMarker
        });
    }
}
