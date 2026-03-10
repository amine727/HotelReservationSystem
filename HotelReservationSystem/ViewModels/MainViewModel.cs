using System.Windows;
using System.Windows.Input;

namespace HotelReservationSystem.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private BaseViewModel _currentView = null!;
        public BaseViewModel CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        private bool _isLoggedIn;
        public bool IsLoggedIn
        {
            get => _isLoggedIn;
            set { _isLoggedIn = value; OnPropertyChanged(); }
        }

        public ICommand ShowDashboardCommand { get; }
        public ICommand ShowClientCommand { get; }
        public ICommand ShowRoomCommand { get; }
        public ICommand ShowReservationCommand { get; }
        public ICommand LogoutCommand { get; }

        public LoginViewModel LoginVM { get; }

        public MainViewModel()
        {
            LoginVM = new LoginViewModel(this);
            CurrentView = LoginVM;
            IsLoggedIn = false;

            ShowDashboardCommand = new RelayCommand(_ => CurrentView = new DashboardViewModel());
            ShowClientCommand = new RelayCommand(_ => CurrentView = new ClientViewModel());
            ShowRoomCommand = new RelayCommand(_ => CurrentView = new RoomViewModel());
            ShowReservationCommand = new RelayCommand(_ => CurrentView = new ReservationViewModel());

            LogoutCommand = new RelayCommand(_ =>
            {
                var result = MessageBox.Show(
                    "Voulez-vous vraiment vous déconnecter ?",
                    "Confirmation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                    return;

                IsLoggedIn = false;
                CurrentView = LoginVM;

                MessageBox.Show(
                    "Déconnexion réussie ✔",
                    "Information",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            });

        }

        public void LoginSuccess()
        {
            IsLoggedIn = true;
            CurrentView = new DashboardViewModel();
        }
    }
}
