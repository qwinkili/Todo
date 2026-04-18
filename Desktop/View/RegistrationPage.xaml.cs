using System;
using System.Windows;
using System.Windows.Controls;
using Desktop.Api;
using Desktop.Helpers;
using Desktop.Models;
using Desktop.Services;
using Desktop.Session;
using Todo.Entities;

namespace Desktop.View
{
    public partial class RegistrationPage : Page
    {
        public RegistrationPage()
        {
            InitializeComponent();
        }

        private async void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text;
            string email = EmailTextBox.Text;
            string password = PasswordTextBox.Password;

            if (!ValidationHelper.IsValidName(name))
            {
                MessageBox.Show("Имя должно содержать минимум 3 символа.");
                return;
            }

            if (!ValidationHelper.IsValidEmail(email))
            {
                MessageBox.Show("Введите корректную почту.");
                return;
            }

            if (!ValidationHelper.IsValidPassword(password))
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов.");
                return;
            }

            try
            {
                RegisterRequest request = new RegisterRequest
                {
                    Name = name,
                    Email = email,
                    Password = password
                };

                AuthResponse response = await ApiClient.RegisterAsync(request);

                if (!string.IsNullOrWhiteSpace(response.Token))
                {
                    TokenStorageService.SaveToken(response.Token);
                }

                SessionManager.CurrentUser = new UserModel
                {
                    Name = name,
                    Email = email
                };

                MainWindow.Instance.Navigate(new MainPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BackToLoginButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.Navigate(new LoginPage());
        }
    }
}