using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using HotelReservationSystem.ViewModels;

namespace HotelReservationSystem.Views
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            var fadeIn = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(350)
            };

            LoginCard.BeginAnimation(OpacityProperty, fadeIn);
        }

        private void PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
                vm.Password = ((PasswordBox)sender).Password;
        }
    }
}
