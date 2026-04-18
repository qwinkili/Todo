using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Desktop.Session;
using Todo.Entities;

namespace Desktop.View
{
    public partial class MainPage : Page
    {
        private TaskModel _selectedTask;

        public MainPage()
        {
            InitializeComponent();
            LoadUserData();
            LoadTasks();
        }

        private void LoadUserData()
        {
            if (SessionManager.CurrentUser != null)
            {
                UserNameTextBlock.Text = SessionManager.CurrentUser.Name;
            }
        }

        private void LoadTasks()
        {
            TasksPanel.Children.Clear();

            if (SessionManager.CurrentUser == null)
                return;

            if (SessionManager.CurrentUser.Tasks.Count == 0)
            {
                ClearTaskDetails();

                Border emptyBorder = new Border
                {
                    Background = Brushes.White,
                    CornerRadius = new CornerRadius(15),
                    BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EAEAEA")),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(20),
                    Margin = new Thickness(0, 0, 0, 10)
                };

                TextBlock emptyText = new TextBlock
                {
                    Text = "У вас пока нет задач. Нажмите \"Добавить задачу\".",
                    FontSize = 16,
                    Foreground = Brushes.Gray,
                    TextWrapping = TextWrapping.Wrap
                };

                emptyBorder.Child = emptyText;
                TasksPanel.Children.Add(emptyBorder);
                return;
            }

            foreach (TaskModel task in SessionManager.CurrentUser.Tasks)
            {
                Border taskBorder = new Border
                {
                    Background = Brushes.White,
                    CornerRadius = new CornerRadius(15),
                    BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EAEAEA")),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(15),
                    Margin = new Thickness(0, 0, 0, 10),
                    Cursor = System.Windows.Input.Cursors.Hand,
                    RenderTransformOrigin = new Point(0.5, 0.5),
                    RenderTransform = new ScaleTransform(1, 1)
                };

                DockPanel dockPanel = new DockPanel();

                CheckBox checkBox = new CheckBox
                {
                    IsChecked = task.IsCompleted,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 10, 0),
                    IsHitTestVisible = false
                };
                DockPanel.SetDock(checkBox, Dock.Left);

                StackPanel textPanel = new StackPanel();

                TextBlock titleText = new TextBlock
                {
                    Text = task.Title,
                    FontSize = 16,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#222"))
                };

                TextBlock dateText = new TextBlock
                {
                    Text = task.Date.ToString("dd.MM.yyyy"),
                    FontSize = 13,
                    Foreground = Brushes.Gray
                };

                textPanel.Children.Add(titleText);
                textPanel.Children.Add(dateText);

                dockPanel.Children.Add(checkBox);
                dockPanel.Children.Add(textPanel);

                taskBorder.Child = dockPanel;

                taskBorder.MouseEnter += TaskBorder_MouseEnter;
                taskBorder.MouseLeave += TaskBorder_MouseLeave;

                taskBorder.MouseLeftButtonUp += (s, e) =>
                {
                    _selectedTask = task;
                    ShowTaskDetails(task);
                };

                TasksPanel.Children.Add(taskBorder);
            }

            _selectedTask = SessionManager.CurrentUser.Tasks[0];
            ShowTaskDetails(_selectedTask);
        }

        private void TaskBorder_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            Border border = sender as Border;
            if (border == null) return;

            ScaleTransform scale = border.RenderTransform as ScaleTransform;
            if (scale == null) return;

            DoubleAnimation animationX = new DoubleAnimation(1.03, TimeSpan.FromMilliseconds(150));
            DoubleAnimation animationY = new DoubleAnimation(1.03, TimeSpan.FromMilliseconds(150));

            scale.BeginAnimation(ScaleTransform.ScaleXProperty, animationX);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, animationY);
        }

        private void TaskBorder_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            Border border = sender as Border;
            if (border == null) return;

            ScaleTransform scale = border.RenderTransform as ScaleTransform;
            if (scale == null) return;

            DoubleAnimation animationX = new DoubleAnimation(1, TimeSpan.FromMilliseconds(150));
            DoubleAnimation animationY = new DoubleAnimation(1, TimeSpan.FromMilliseconds(150));

            scale.BeginAnimation(ScaleTransform.ScaleXProperty, animationX);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, animationY);
        }

        private void ShowTaskDetails(TaskModel task)
        {
            SelectedTaskTitleTextBlock.Text = task.Title;
            SelectedTaskDateTextBlock.Text = task.Date.ToString("dd.MM.yyyy");
            SelectedTaskDescriptionTextBlock.Text = task.Description;
        }

        private void ClearTaskDetails()
        {
            SelectedTaskTitleTextBlock.Text = "";
            SelectedTaskDateTextBlock.Text = "";
            SelectedTaskDescriptionTextBlock.Text = "";
            _selectedTask = null;
        }

        private void CompleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTask == null)
            {
                MessageBox.Show("Сначала выберите задачу.");
                return;
            }

            _selectedTask.IsCompleted = true;
            MessageBox.Show("Задача отмечена как выполненная.");
            LoadTasks();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTask == null)
            {
                MessageBox.Show("Сначала выберите задачу.");
                return;
            }

            SessionManager.CurrentUser.Tasks.Remove(_selectedTask);
            MessageBox.Show("Задача удалена.");
            LoadTasks();
        }

        private void AddTaskButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.Navigate(new AddTaskPage());
        }

        private void HistoryButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.Navigate(new HistoryPage());
        }
    }
}