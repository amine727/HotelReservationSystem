using HotelReservationSystem.Data;
using System.Windows.Input;

namespace HotelReservationSystem.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        private int _clientsCount;
        public int ClientsCount
        {
            get => _clientsCount;
            set { _clientsCount = value; OnPropertyChanged(); }
        }

        private int _roomsCount;
        public int RoomsCount
        {
            get => _roomsCount;
            set { _roomsCount = value; OnPropertyChanged(); }
        }

        private int _availableRoomsCount;
        public int AvailableRoomsCount
        {
            get => _availableRoomsCount;
            set { _availableRoomsCount = value; OnPropertyChanged(); }
        }

        private int _reservationsCount;
        public int ReservationsCount
        {
            get => _reservationsCount;
            set { _reservationsCount = value; OnPropertyChanged(); }
        }

        private double _occupancyRate;
        public double OccupancyRate
        {
            get => _occupancyRate;
            set
            {
                _occupancyRate = value;
                OnPropertyChanged();
            }
        }

        public ICommand RefreshCommand { get; }

        public DashboardViewModel()
        {
            LoadStats();
            RefreshCommand = new RelayCommand(_ => LoadStats());
        }

        private void LoadStats()
        {
            using var db = new HotelDbContext();

            ClientsCount = db.Clients.Count();
            RoomsCount = db.Rooms.Count();
            AvailableRoomsCount = db.Rooms.Count(r => r.IsAvailable);
            ReservationsCount = db.Reservations.Count();
            int totalRooms = RoomsCount;
            int reservedRooms = RoomsCount - AvailableRoomsCount;

            OccupancyRate = totalRooms == 0 ? 0 :
                (double)reservedRooms / totalRooms * 100;

        }
    }
}
