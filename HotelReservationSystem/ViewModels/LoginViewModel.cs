using HotelReservationSystem.Data;
using System.Linq;
using System.Windows.Input;

namespace HotelReservationSystem.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly MainViewModel _mainVM;

        private string _username = "";
        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(); }
        }

        private string _password = "";
        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        private string _errorMessage = "";
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public ICommand LoginCommand { get; }
        public ICommand ShowRegisterCommand { get; }

        public LoginViewModel(MainViewModel mainVM)
        {
            _mainVM = mainVM;

            LoginCommand = new RelayCommand(_ => Login());
            ShowRegisterCommand = new RelayCommand(_ =>
            {
                _mainVM.CurrentView = new RegisterViewModel(_mainVM);
            });
        }

        private void Login()
        {
            ErrorMessage = "";

            using var db = new HotelDbContext();
            var user = db.Users
                         .FirstOrDefault(u => u.Username == Username && u.Password == Password);

            if (user != null)
                _mainVM.LoginSuccess();
            else
                ErrorMessage = "Nom d'utilisateur ou mot de passe incorrect";
        }
    }
}
