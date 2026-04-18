using System.Windows;
using Desktop.Api;
using Desktop.Database;
using Desktop.Services;

namespace Desktop
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            DatabaseInitializer.Initialize();

            string savedToken = TokenStorageService.GetToken();

            if (!string.IsNullOrWhiteSpace(savedToken))
            {
                AuthState.Token = savedToken;
            }
        }
    }
}