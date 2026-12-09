using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TaskPlannerWPF.Models;

/// <summary>Модель одной задачи. Уведомляет интерфейс об изменении свойств.</summary>
public sealed class TaskItem : INotifyPropertyChanged
{
    private string _title = string.Empty;
    private string _description = string.Empty;
    private DateTime _deadline = DateTime.Today;
    private TaskPriority _priority = TaskPriority.Средний;
    private TaskStatus _status = TaskStatus.Активная;

    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title
    {
        get => _title;
        set
        {
            string normalized = value?.Trim() ?? string.Empty;
            if (_title == normalized) return;
            _title = normalized;
            OnPropertyChanged();
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            string normalized = value?.Trim() ?? string.Empty;
            if (_description == normalized) return;
            _description = normalized;
            OnPropertyChanged();
        }
    }

    public DateTime Deadline
    {
        get => _deadline;
        set
        {
            DateTime normalized = value.Date;
            if (_deadline == normalized) return;
            _deadline = normalized;
            OnPropertyChanged();
            OnPropertyChanged(nameof(DeadlineText));
        }
    }

    public TaskPriority Priority
    {
        get => _priority;
        set
        {
            if (_priority == value) return;
            _priority = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(PriorityText));
        }
    }

    public TaskStatus Status
    {
        get => _status;
        set
        {
            if (_status == value) return;
            _status = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsCompleted));
        }
    }

    public bool IsCompleted
    {
        get => Status == TaskStatus.Выполнена;
        set => Status = value ? TaskStatus.Выполнена : TaskStatus.Активная;
    }

    public string DeadlineText => Deadline.ToString("dd.MM.yyyy");
    public string PriorityText => Priority.ToString();

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
