using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Desktop.Api;
using Desktop.Base;
using Desktop.Commands;
using Desktop.Models;
using Desktop.Services;
using Desktop.Session;

namespace Desktop.ViewModel
{
    public class MainViewModel : ViewModelBase
    {
        private TaskDto _selectedTask;
        private string _userName;

        public ObservableCollection<TaskDto> Tasks { get; set; }

        public TaskDto SelectedTask
        {
            get => _selectedTask;
            set
            {
                _selectedTask = value;
                OnPropertyChanged();
            }
        }

        public string UserName
        {
            get => _userName;
            set
            {
                _userName = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoadTasksCommand { get; }
        public ICommand CompleteTaskCommand { get; }
        public ICommand DeleteTaskCommand { get; }
        public ICommand OpenAddTaskCommand { get; }
        public ICommand OpenHistoryCommand { get; }
        public ICommand LogoutCommand { get; }

        public MainViewModel()
        {
            Tasks = new ObservableCollection<TaskDto>();

            if (SessionManager.CurrentUser != null)
            {
                UserName = SessionManager.CurrentUser.Name;
            }

            LoadTasksCommand = new RelayCommand(async _ => await LoadTasks());
            CompleteTaskCommand = new RelayCommand(async _ => await CompleteTask());
            DeleteTaskCommand = new RelayCommand(async _ => await DeleteTask());

            OpenAddTaskCommand = new RelayCommand(_ =>
            {
                MainWindow.Instance.Navigate(new Desktop.View.AddTaskPage());
            });

            OpenHistoryCommand = new RelayCommand(_ =>
            {
                MainWindow.Instance.Navigate(new Desktop.View.HistoryPage());
            });

            LogoutCommand = new RelayCommand(_ =>
            {
                AuthState.Token = null;
                TokenStorageService.ClearToken();
                SessionManager.CurrentUser = null;
                MainWindow.Instance.Navigate(new Desktop.View.LoginPage());
            });
        }

        public async System.Threading.Tasks.Task LoadTasks()
        {
            try
            {
                var tasks = await ApiClient.GetTasksAsync();

                Tasks.Clear();

                foreach (var task in tasks)
                {
                    Tasks.Add(task);
                }

                SelectedTask = Tasks.FirstOrDefault();

                OnPropertyChanged(nameof(Tasks));
                OnPropertyChanged(nameof(HasTasks));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public bool HasTasks => Tasks.Count > 0;

        private async System.Threading.Tasks.Task CompleteTask()
        {
            if (SelectedTask == null)
            {
                MessageBox.Show("Сначала выберите задачу.");
                return;
            }

            try
            {
                await ApiClient.CompleteTaskAsync(SelectedTask.Id);
                MessageBox.Show("Задача отмечена как выполненная.");
                await LoadTasks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async System.Threading.Tasks.Task DeleteTask()
        {
            if (SelectedTask == null)
            {
                MessageBox.Show("Сначала выберите задачу.");
                return;
            }

            try
            {
                await ApiClient.DeleteTaskAsync(SelectedTask.Id);
                MessageBox.Show("Задача удалена.");
                await LoadTasks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}