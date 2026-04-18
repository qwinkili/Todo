using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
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
            Navigate(new LoginPage());
        }

        public void Navigate(Page page)
        {
            page.Opacity = 0;
            MainFrame.Navigate(page);

            page.Loaded += (s, e) =>
            {
                DoubleAnimation fadeAnimation = new DoubleAnimation
                {
                    From = 0,
                    To = 1,
                    Duration = TimeSpan.FromMilliseconds(300)
                };

                page.BeginAnimation(OpacityProperty, fadeAnimation);
            };
        }
    }
}