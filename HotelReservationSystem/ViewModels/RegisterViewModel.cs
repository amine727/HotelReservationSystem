using HotelReservationSystem.Data;
using HotelReservationSystem.Models;
using System.Linq;
using System.Windows.Input;

namespace HotelReservationSystem.ViewModels
{
    public class RegisterViewModel : BaseViewModel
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

        public ICommand RegisterCommand { get; }
        public ICommand BackToLoginCommand { get; }

        public RegisterViewModel(MainViewModel mainVM)
        {
            _mainVM = mainVM;

            RegisterCommand = new RelayCommand(_ => Register());
            BackToLoginCommand = new RelayCommand(_ =>
            {
                _mainVM.CurrentView = _mainVM.LoginVM;
            });
        }

        private void Register()
        {
            using var db = new HotelDbContext();

            if (db.Users.Any(u => u.Username == Username))
            {
                ErrorMessage = "Ce nom d'utilisateur existe déjà";
                return;
            }

            db.Users.Add(new User
            {
                Username = Username,
                Password = Password
            });

            db.SaveChanges();
            _mainVM.CurrentView = _mainVM.LoginVM;
        }
    }
}
