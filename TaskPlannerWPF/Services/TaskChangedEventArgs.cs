using TaskPlannerWPF.Models;

namespace TaskPlannerWPF.Services;

/// <summary>Данные события об изменении списка задач.</summary>
public sealed class TaskChangedEventArgs : EventArgs
{
    public TaskItem? Task { get; }
    public string Action { get; }

    public TaskChangedEventArgs(TaskItem? task, string action)
    {
        Task = task;
        Action = action;
    }
}
