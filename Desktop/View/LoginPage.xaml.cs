using System;
using System.Windows;
using System.Windows.Controls;
using Desktop.Api;
using Desktop.Helpers;
using Desktop.Repository;
using Desktop.Session;
using Desktop.Models;
using Todo.Entities;

namespace Desktop.View
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailTextBox.Text;
            string password = PasswordTextBox.Password;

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
                LoginRequest request = new LoginRequest
                {
                    Email = email,
                    Password = password
                };

                await ApiClient.LoginAsync(request);

                UserModel user = new UserModel
                {
                    Email = email,
                    Name = email
                };

                SessionManager.CurrentUser = user;

                MainWindow.Instance.Navigate(new MainPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CreateAccountButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.Navigate(new RegistrationPage());
        }
    }
}