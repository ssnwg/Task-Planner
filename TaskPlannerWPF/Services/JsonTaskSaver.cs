using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using TaskPlannerWPF.Interfaces;
using TaskPlannerWPF.Models;

namespace TaskPlannerWPF.Services;

/// <summary>Загружает и сохраняет задачи в JSON-файл.</summary>
public sealed class JsonTaskSaver : ISaveList<List<TaskItem>>
{
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public List<TaskItem> Load(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Не указан путь к файлу.", nameof(path));
        if (!File.Exists(path)) return new List<TaskItem>();

        string json = File.ReadAllText(path);
        if (string.IsNullOrWhiteSpace(json)) return new List<TaskItem>();

        return JsonSerializer.Deserialize<List<TaskItem>>(json, _options)
               ?? new List<TaskItem>();
    }

    public void Save(List<TaskItem> data, string path)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Не указан путь к файлу.", nameof(path));

        string fullPath = Path.GetFullPath(path);
        string? directory = Path.GetDirectoryName(fullPath);
        if (string.IsNullOrWhiteSpace(directory))
            throw new IOException("Не удалось определить папку для сохранения задач.");

        Directory.CreateDirectory(directory);
        string temporaryPath = fullPath + ".tmp";
        try
        {
            string json = JsonSerializer.Serialize(data, _options);
            File.WriteAllText(temporaryPath, json);
            File.Move(temporaryPath, fullPath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }
}
