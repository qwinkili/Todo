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
    public class LoginViewModel : ViewModelBase
    {
        private string _email;
        private string _password;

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

        public ICommand LoginCommand { get; }
        public ICommand OpenRegistrationCommand { get; }

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(async _ => await Login());
            OpenRegistrationCommand = new RelayCommand(_ =>
            {
                MainWindow.Instance.Navigate(new Desktop.View.RegistrationPage());
            });

            if (!string.IsNullOrWhiteSpace(AuthState.Token))
            {
                SessionManager.CurrentUser = new UserModel
                {
                    Name = "Authorized user",
                    Email = "saved@token"
                };

                MainWindow.Instance.Navigate(new Desktop.View.MainPage());
            }
        }

        private async System.Threading.Tasks.Task Login()
        {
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
                LoginRequest request = new LoginRequest
                {
                    Email = Email,
                    Password = Password
                };

                AuthResponse response = await ApiClient.LoginAsync(request);
                TokenStorageService.SaveToken(response.Token);

                SessionManager.CurrentUser = new UserModel
                {
                    Email = Email,
                    Name = Email
                };

                MainWindow.Instance.Navigate(new Desktop.View.MainPage());
            }
            catch (Exception ex)
            {
                MessageService.ShowError(ex.Message);
            }
        }
    }
}