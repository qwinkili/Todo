using Desktop.Base;

namespace Desktop.Services
{
    public class LoadingService : ViewModelBase
    {
        private static LoadingService _instance;
        public static LoadingService Instance => _instance ??= new LoadingService();

        private bool _isLoading;

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }
    }
}