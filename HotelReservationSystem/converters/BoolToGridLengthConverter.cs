using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace HotelReservationSystem.Converters
{
    public class BoolToGridLengthConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isLoggedIn = value is bool b && b;
            return isLoggedIn ? new GridLength(220) : new GridLength(0);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
