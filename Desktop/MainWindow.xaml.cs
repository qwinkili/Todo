using System.Windows;
using Desktop.Services;

namespace Desktop
{
    public partial class MainWindow : Window
    {
        public static MainWindow Instance { get; private set; }

        public MainWindow()
        {
            InitializeComponent();
            Instance = this;
            DataContext = LoadingService.Instance;

            Navigate(new Desktop.View.LoginPage());
        }

        public void Navigate(object page)
        {
            MainFrame.Navigate(page);
        }
    }
}