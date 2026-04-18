using System;
using System.Windows;
using System.Windows.Input;
using Desktop.Api;
using Desktop.Base;
using Desktop.Commands;
using Desktop.Helpers;
using Desktop.Models;
using Desktop.Services;
using Desktop.Session;
using Todo.Entities;

namespace Desktop.ViewModel
{
    public class RegistrationViewModel : ViewModelBase
    {
        private string _name;
        private string _email;
        private string _password;

        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged();
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
            }
        }

        public ICommand RegisterCommand { get; }
        public ICommand BackCommand { get; }

        public RegistrationViewModel()
        {
            RegisterCommand = new RelayCommand(async _ => await Register());
            BackCommand = new RelayCommand(_ =>
            {
                MainWindow.Instance.Navigate(new Desktop.View.LoginPage());
            });
        }

        private async System.Threading.Tasks.Task Register()
        {
            if (!ValidationHelper.IsValidName(Name))
            {
                MessageBox.Show("Имя должно содержать минимум 3 символа.");
                return;
            }

            if (!ValidationHelper.IsValidEmail(Email))
            {
                MessageBox.Show("Введите корректную почту.");
                return;
            }

            if (!ValidationHelper.IsValidPassword(Password))
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов.");
                return;
            }

            try
            {
                RegisterRequest request = new RegisterRequest
                {
                    Name = Name,
                    Email = Email,
                    Password = Password
                };

                AuthResponse response = await ApiClient.RegisterAsync(request);

                if (!string.IsNullOrWhiteSpace(response.Token))
                {
                    TokenStorageService.SaveToken(response.Token);
                }

                SessionManager.CurrentUser = new UserModel
                {
                    Name = Name,
                    Email = Email
                };

                MainWindow.Instance.Navigate(new Desktop.View.MainPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}