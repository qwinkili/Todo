using System.Windows;
using System.Windows.Controls;

namespace Desktop.View
{
    public partial class RegistrationPage : Page
    {
        public RegistrationPage()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Пока MainPage не создан.");
        }

        private void BackToLoginButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.Navigate(new LoginPage());
        }
    }
}