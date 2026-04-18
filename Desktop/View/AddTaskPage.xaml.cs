using System;
using System.Windows;
using System.Windows.Controls;
using Desktop.Session;
using Todo.Entities;

namespace Desktop.View
{
    public partial class AddTaskPage : Page
    {
        public AddTaskPage()
        {
            InitializeComponent();
            TaskDatePicker.SelectedDate = DateTime.Now;
            CategoryComboBox.SelectedIndex = 0;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string title = TitleTextBox.Text;
            string description = DescriptionTextBox.Text;
            DateTime? date = TaskDatePicker.SelectedDate;
            ComboBoxItem selectedCategory = CategoryComboBox.SelectedItem as ComboBoxItem;

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Введите название задачи.");
                return;
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                MessageBox.Show("Введите описание задачи.");
                return;
            }

            if (date == null)
            {
                MessageBox.Show("Выберите дату.");
                return;
            }

            if (selectedCategory == null)
            {
                MessageBox.Show("Выберите категорию.");
                return;
            }

            TaskModel task = new TaskModel(
                title,
                description,
                date.Value,
                selectedCategory.Content.ToString()
            );

            SessionManager.CurrentUser.Tasks.Add(task);
            MessageBox.Show("Задача добавлена.");
            MainWindow.Instance.Navigate(new MainPage());
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.Navigate(new MainPage());
        }
    }
}