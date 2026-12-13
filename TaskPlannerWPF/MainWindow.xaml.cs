using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using TaskPlannerWPF.Models;
using TaskStatus = TaskPlannerWPF.Models.TaskStatus;
using TaskPlannerWPF.Services;
using TaskPlannerWPF.Views;

namespace TaskPlannerWPF;

public partial class MainWindow : Window
{
    private readonly TaskManager _manager = new();
    private readonly JsonTaskSaver _saver = new();
    private readonly string _dataPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "TaskPlannerWPF", "tasks.json");
    private bool _safeToSaveOnClose;

    public MainWindow()
    {
        InitializeComponent();
        _manager.TasksChanged += Manager_TasksChanged;

        try
        {
            List<TaskItem> savedTasks = _saver.Load(_dataPath);
            _manager.Load(savedTasks);
            _safeToSaveOnClose = true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or NotSupportedException)
        {
            _safeToSaveOnClose = false;
            MessageBox.Show(
                "Не удалось прочитать сохранённые задачи. Исходный файл оставлен без изменений, чтобы не потерять данные.\n\n" + ex.Message,
                "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        RefreshTasks();
    }

    private void AddTask_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AddTaskWindow { Owner = this };
        if (dialog.ShowDialog() != true || dialog.CreatedTask is null) return;
        try
        {
            _manager.AddTask(dialog.CreatedTask);
            SaveTasks();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось добавить задачу.\n\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void EditTask_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: Guid id }) return;
        TaskItem? task = _manager.Tasks.FirstOrDefault(item => item.Id == id);
        if (task is null) return;

        var dialog = new AddTaskWindow(task) { Owner = this };
        if (dialog.ShowDialog() != true || dialog.CreatedTask is null) return;

        try
        {
            _manager.UpdateTask(id, dialog.CreatedTask);
            SaveTasks();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось изменить задачу.\n\n" + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void DeleteTask_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: Guid id }) return;
        _manager.DeleteTask(id);
        SaveTasks();
    }

    private void ToggleStatus_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: Guid id }) return;
        TaskItem? task = _manager.Tasks.FirstOrDefault(item => item.Id == id);
        if (task is null) return;
        TaskStatus newStatus = task.IsCompleted ? TaskStatus.Активная : TaskStatus.Выполнена;
        _manager.ChangeStatus(id, newStatus);
        SaveTasks();
    }

    private void Filter_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (IsInitialized) RefreshTasks();
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (IsInitialized) RefreshTasks();
    }

    private void Manager_TasksChanged(object? sender, TaskChangedEventArgs e) => RefreshTasks();

    private void RefreshTasks()
    {
        if (!IsInitialized) return;
        string filter = (StatusFilter.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Все задачи";
        string sort = (SortBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "По сроку";
        string search = SearchBox?.Text?.Trim() ?? string.Empty;
        IEnumerable<TaskItem> visibleTasks = _manager.GetTasks(filter, sort);
        if (!string.IsNullOrWhiteSpace(search))
        {
            visibleTasks = visibleTasks.Where(task =>
                task.Title.Contains(search, StringComparison.CurrentCultureIgnoreCase) ||
                task.Description.Contains(search, StringComparison.CurrentCultureIgnoreCase));
        }
        TasksList.ItemsSource = visibleTasks.ToList();
        TotalCountText.Text = _manager.Tasks.Count.ToString();
        DoneCountText.Text = _manager.CompletedCount.ToString();
        RemainingCountText.Text = _manager.ActiveCount.ToString();
        EmptyText.Visibility = TasksList.Items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void SaveTasks()
    {
        try
        {
            _saver.Save(_manager.Tasks.ToList(), _dataPath);
            _safeToSaveOnClose = true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or NotSupportedException)
        {
            MessageBox.Show("Не удалось сохранить задачи. Проверьте доступ к папке и свободное место на диске.\n\n" + ex.Message,
                "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Window_Closing(object? sender, CancelEventArgs e)
    {
        if (_safeToSaveOnClose) SaveTasks();
    }
}
