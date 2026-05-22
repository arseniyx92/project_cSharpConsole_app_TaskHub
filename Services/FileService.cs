using System.Text.Json;
using TaskHub.Models;

namespace TaskHub.Services;

// async сервис для работы с файлами
public static class FileService
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private const string DefaultFileName = "tasks.json";

    // сохранение задач в json (async)
    public static async Task SaveTasksAsync(List<TaskItem> tasks, string fileName = DefaultFileName)
    {
        try
        {
            string json = JsonSerializer.Serialize(tasks, _jsonOptions);
            await File.WriteAllTextAsync(fileName, json);
            Console.WriteLine($"Задачи сохранены в '{fileName}' ({tasks.Count} шт.)");
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new IOException($"Нет доступа к файлу '{fileName}': {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new IOException($"Ошибка сохранения файла '{fileName}': {ex.Message}", ex);
        }
    }

    // загрузка задач из json (async)
    public static async Task<List<TaskItem>> LoadTasksAsync(string fileName = DefaultFileName)
    {
        try
        {
            if (!File.Exists(fileName))
            {
                Console.WriteLine($"Файл '{fileName}' не найден, создаем пустой список.");
                return new List<TaskItem>();
            }

            string json = await File.ReadAllTextAsync(fileName);

            if (string.IsNullOrWhiteSpace(json))
            {
                Console.WriteLine($"Файл '{fileName}' пуст.");
                return new List<TaskItem>();
            }

            var tasks = JsonSerializer.Deserialize<List<TaskItem>>(json, _jsonOptions);
            Console.WriteLine($"Загружено задач из '{fileName}': {tasks?.Count ?? 0} шт.");
            return tasks ?? new List<TaskItem>();
        }
        catch (JsonException ex)
        {
            throw new FormatException($"Ошибка формата в файле '{fileName}': {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new IOException($"Ошибка чтения файла '{fileName}': {ex.Message}", ex);
        }
    }

    public static bool FileExists(string fileName = DefaultFileName)
    {
        return File.Exists(fileName);
    }
}
