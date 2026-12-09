using System.Windows;
using System.Windows.Controls;
using TaskPlannerWPF.Models;
using TaskStatus = TaskPlannerWPF.Models.TaskStatus;

namespace TaskPlannerWPF.Views;

public partial class AddTaskWindow : Window
{
    private readonly TaskItem? _taskBeingEdited;
    public TaskItem? CreatedTask { get; private set; }

    public AddTaskWindow(TaskItem? taskToEdit = null)
    {
        InitializeComponent();
        _taskBeingEdited = taskToEdit;

        if (taskToEdit is null)
        {
            Title = "Новая задача";
            WindowTitleText.Text = "Новая задача ♡";
            SubtitleText.Text = "Заполни детали, чтобы ничего не забыть.";
            DeadlinePicker.SelectedDate = DateTime.Today;
            PriorityBox.SelectedIndex = 1;
        }
        else
        {
            Title = "Редактирование задачи";
            WindowTitleText.Text = "Изменить задачу ✎";
            SubtitleText.Text = "Внеси изменения и сохрани их.";
            TitleBox.Text = taskToEdit.Title;
            DescriptionBox.Text = taskToEdit.Description;
            DeadlinePicker.SelectedDate = taskToEdit.Deadline;
            PriorityBox.SelectedIndex = (int)taskToEdit.Priority;
            SaveButton.Content = "Сохранить изменения";
        }

        TitleBox.Focus();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        string title = TitleBox.Text.Trim();
        if (title.Length == 0)
        {
            ErrorText.Text = "Пожалуйста, введи название задачи.";
            TitleBox.Focus();
            return;
        }

        if (PriorityBox.SelectedItem is not ComboBoxItem selectedPriority ||
            !Enum.TryParse(selectedPriority.Content?.ToString(), out TaskPriority priority))
        {
            ErrorText.Text = "Пожалуйста, выбери приоритет задачи.";
            PriorityBox.Focus();
            return;
        }

        CreatedTask = new TaskItem
        {
            Id = _taskBeingEdited?.Id ?? Guid.NewGuid(),
            Title = title,
            Description = DescriptionBox.Text.Trim(),
            Deadline = (DeadlinePicker.SelectedDate ?? DateTime.Today).Date,
            Priority = priority,
            Status = _taskBeingEdited?.Status ?? TaskStatus.Активная
        };
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
