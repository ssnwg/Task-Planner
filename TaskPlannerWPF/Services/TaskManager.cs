using System.Collections.ObjectModel;
using TaskPlannerWPF.Models;
using TaskStatus = TaskPlannerWPF.Models.TaskStatus;

namespace TaskPlannerWPF.Services;

/// <summary>Единое место для добавления, редактирования, удаления, фильтрации и сортировки задач.</summary>
public sealed class TaskManager
{
    private readonly ObservableCollection<TaskItem> _tasks = new();
    public ReadOnlyObservableCollection<TaskItem> Tasks { get; }
    public int CompletedCount => _tasks.Count(task => task.Status == TaskStatus.Выполнена);
    public int ActiveCount => _tasks.Count(task => task.Status == TaskStatus.Активная);
    public event EventHandler<TaskChangedEventArgs>? TasksChanged;

    public TaskManager()
    {
        Tasks = new ReadOnlyObservableCollection<TaskItem>(_tasks);
    }

    public void Load(IEnumerable<TaskItem>? tasks)
    {
        _tasks.Clear();
        if (tasks is not null)
        {
            var usedIds = new HashSet<Guid>();
            foreach (TaskItem? task in tasks)
            {
                if (task is null || string.IsNullOrWhiteSpace(task.Title)) continue;
                if (task.Id == Guid.Empty || !usedIds.Add(task.Id))
                {
                    task.Id = Guid.NewGuid();
                    usedIds.Add(task.Id);
                }
                if (!Enum.IsDefined(task.Priority)) task.Priority = TaskPriority.Средний;
                if (!Enum.IsDefined(task.Status)) task.Status = TaskStatus.Активная;
                _tasks.Add(task);
            }
        }
        OnTasksChanged(null, "loaded");
    }

    public void AddTask(TaskItem task)
    {
        ArgumentNullException.ThrowIfNull(task);
        ValidateTask(task);
        if (task.Id == Guid.Empty || _tasks.Any(existing => existing.Id == task.Id)) task.Id = Guid.NewGuid();
        _tasks.Add(task);
        OnTasksChanged(task, "added");
    }

    public bool UpdateTask(Guid id, TaskItem updatedTask)
    {
        ArgumentNullException.ThrowIfNull(updatedTask);
        ValidateTask(updatedTask);
        TaskItem? existing = _tasks.FirstOrDefault(item => item.Id == id);
        if (existing is null) return false;

        existing.Title = updatedTask.Title;
        existing.Description = updatedTask.Description;
        existing.Deadline = updatedTask.Deadline;
        existing.Priority = updatedTask.Priority;
        existing.Status = updatedTask.Status;
        OnTasksChanged(existing, "updated");
        return true;
    }

    public bool DeleteTask(Guid id)
    {
        TaskItem? task = _tasks.FirstOrDefault(item => item.Id == id);
        if (task is null) return false;
        _tasks.Remove(task);
        OnTasksChanged(task, "deleted");
        return true;
    }

    public bool ChangeStatus(Guid id, TaskStatus status)
    {
        if (!Enum.IsDefined(status)) throw new ArgumentOutOfRangeException(nameof(status), "Неизвестный статус задачи.");
        TaskItem? task = _tasks.FirstOrDefault(item => item.Id == id);
        if (task is null) return false;
        if (task.Status == status) return true;
        task.Status = status;
        OnTasksChanged(task, "status");
        return true;
    }

    public IEnumerable<TaskItem> GetTasks(string? filter, string? sort)
    {
        IEnumerable<TaskItem> result = _tasks;
        result = filter switch
        {
            "Активные" => result.Where(task => task.Status == TaskStatus.Активная),
            "Выполненные" => result.Where(task => task.Status == TaskStatus.Выполнена),
            _ => result
        };
        return sort switch
        {
            "По приоритету" => result.OrderByDescending(task => task.Priority).ThenBy(task => task.Deadline).ThenBy(task => task.Title),
            _ => result.OrderBy(task => task.Deadline).ThenByDescending(task => task.Priority).ThenBy(task => task.Title)
        };
    }

    private static void ValidateTask(TaskItem task)
    {
        if (string.IsNullOrWhiteSpace(task.Title))
            throw new ArgumentException("У задачи должно быть название.", nameof(task));
        if (!Enum.IsDefined(task.Priority))
            throw new ArgumentException("Выбран неизвестный приоритет задачи.", nameof(task));
        if (!Enum.IsDefined(task.Status))
            throw new ArgumentException("Выбран неизвестный статус задачи.", nameof(task));
    }

    private void OnTasksChanged(TaskItem? task, string action) =>
        TasksChanged?.Invoke(this, new TaskChangedEventArgs(task, action));
}
