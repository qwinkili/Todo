using System;
using System.Windows;
using Desktop.Helpers;
using Desktop.Repository;
using Desktop.Session;
using Todo.Entities;

namespace Desktop.Views
{
    public partial class RegistrationWindow : Window
    {
        public RegistrationWindow()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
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
                UserModel user = new UserModel(name, email, password);
                UserRepository.Register(user);
                SessionManager.CurrentUser = user;

                MainEmptyWindow mainEmptyWindow = new MainEmptyWindow();
                mainEmptyWindow.Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BackToLoginButton_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            Close();
        }
    }
}