using System;
using System.Windows;
using Desktop.Helpers;
using Desktop.Repository;
using Todo.Entities;

namespace Desktop.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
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
                UserModel user = UserRepository.Login(email, password);

                MessageBox.Show($"Добро пожаловать, {user.Name}!");

                MainEmptyWindow mainEmptyWindow = new MainEmptyWindow();
                mainEmptyWindow.Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CreateAccountButton_Click(object sender, RoutedEventArgs e)
        {
            RegistrationWindow registrationWindow = new RegistrationWindow();
            registrationWindow.Show();
            Close();
        }
    }
}