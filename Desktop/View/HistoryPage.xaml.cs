using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Desktop.Session;
using Todo.Entities;

namespace Desktop.View
{
    public partial class HistoryPage : Page
    {
        public HistoryPage()
        {
            InitializeComponent();
            LoadHistory();
        }

        private void LoadHistory()
        {
            HistoryTasksPanel.Children.Clear();

            if (SessionManager.CurrentUser == null)
                return;

            foreach (TaskModel task in SessionManager.CurrentUser.Tasks)
            {
                if (!task.IsCompleted)
                    continue;

                Border taskBorder = new Border
                {
                    Background = Brushes.White,
                    CornerRadius = new CornerRadius(15),
                    BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EAEAEA")),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(15),
                    Margin = new Thickness(0, 0, 0, 10)
                };

                StackPanel stackPanel = new StackPanel();

                TextBlock titleText = new TextBlock
                {
                    Text = task.Title,
                    FontSize = 18,
                    FontWeight = FontWeights.Bold
                };

                TextBlock dateText = new TextBlock
                {
                    Text = task.Date.ToString("dd.MM.yyyy"),
                    FontSize = 13,
                    Foreground = Brushes.Gray
                };

                TextBlock descriptionText = new TextBlock
                {
                    Text = task.Description,
                    FontSize = 14,
                    Foreground = Brushes.DimGray,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 10, 0, 0)
                };

                stackPanel.Children.Add(titleText);
                stackPanel.Children.Add(dateText);
                stackPanel.Children.Add(descriptionText);

                taskBorder.Child = stackPanel;
                HistoryTasksPanel.Children.Add(taskBorder);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.Navigate(new MainPage());
        }
    }
}