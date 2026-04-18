using System.Windows.Controls;
using Desktop.ViewModel;

namespace Desktop.View
{
    public partial class RegistrationPage : Page
    {
        public RegistrationPage()
        {
            InitializeComponent();
            DataContext = new RegistrationViewModel();
        }
    }
}