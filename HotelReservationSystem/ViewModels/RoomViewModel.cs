using HotelReservationSystem.Data;
using HotelReservationSystem.Models;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace HotelReservationSystem.ViewModels
{
    public class RoomViewModel : BaseViewModel
    {
        public ObservableCollection<Room> Rooms { get; set; }

        private Room _selectedRoom = new Room();
        public Room SelectedRoom
        {
            get => _selectedRoom;
            set
            {
                _selectedRoom = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedType)); // ⭐ pour rafraîchir le ComboBox
            }
        }


        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ClearCommand { get; }

        public RoomViewModel()
        {
            Rooms = new ObservableCollection<Room>();
            LoadRooms();

            AddCommand = new RelayCommand(_ => AddRoom());
            UpdateCommand = new RelayCommand(_ => UpdateRoom(), _ => SelectedRoom?.Id > 0);
            DeleteCommand = new RelayCommand(_ => DeleteRoom(), _ => SelectedRoom?.Id > 0);
            ClearCommand = new RelayCommand(_ => SelectedRoom = new Room());
        }

        private void UpdatePriceByType()
        {
            switch (SelectedRoom.Type)
            {
                case "Standard":
                    SelectedRoom.Prix = 800;
                    break;
                case "Deluxe":
                    SelectedRoom.Prix = 1200;
                    break;
                case "Suite":
                    SelectedRoom.Prix = 1800;
                    break;
            }
        }
        public ObservableCollection<string> RoomTypes { get; } =
    new ObservableCollection<string> { "Standard", "Deluxe", "Suite" };


        public string SelectedType
        {
            get => SelectedRoom?.Type;
            set
            {
                if (SelectedRoom == null) return;

                SelectedRoom.Type = value;
                UpdatePriceByType();                 // ⭐ met à jour le prix automatiquement
                OnPropertyChanged(nameof(SelectedRoom)); // rafraîchit l’UI (dont Prix)
            }
        }



        private void LoadRooms()
        {
            using var db = new HotelDbContext();
            Rooms.Clear();
            foreach (var r in db.Rooms.ToList())
                Rooms.Add(r);
        }

        private void AddRoom()
        {
            UpdatePriceByType();

            using var db = new HotelDbContext();
            db.Rooms.Add(SelectedRoom);
            db.SaveChanges();

            LoadRooms();
            SelectedRoom = new Room();

            System.Windows.MessageBox.Show(
                "Chambre ajoutée avec succès ✔",
                "Succès",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information);
        }



        private void UpdateRoom()
        {
            UpdatePriceByType();

            using var db = new HotelDbContext();
            db.Rooms.Update(SelectedRoom);
            db.SaveChanges();

            LoadRooms();

            System.Windows.MessageBox.Show(
                "Chambre modifiée avec succès ✔",
                "Succès",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information);
        }



        private void DeleteRoom()
        {
            var result = System.Windows.MessageBox.Show(
                "Voulez-vous vraiment supprimer cette chambre ?",
                "Confirmation",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Warning);

            if (result != System.Windows.MessageBoxResult.Yes)
                return;

            using var db = new HotelDbContext();
            db.Rooms.Remove(SelectedRoom);
            db.SaveChanges();

            LoadRooms();
            SelectedRoom = new Room();

            System.Windows.MessageBox.Show(
                "Chambre supprimée avec succès ✔",
                "Succès",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information);
        }

    }
}
