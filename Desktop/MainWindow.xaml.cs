using System.Windows;
using Desktop.View;

namespace Desktop
{
    public partial class MainWindow : Window
    {
        public static MainWindow Instance { get; private set; }

        public MainWindow()
        {
            InitializeComponent();
            Instance = this;
            MainFrame.Navigate(new LoginPage());
        }

        public void Navigate(object page)
        {
            MainFrame.Navigate(page);
        }
    }
}