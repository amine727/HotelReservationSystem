using HotelReservationSystem.Data;
using HotelReservationSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace HotelReservationSystem.ViewModels
{
    public class ReservationViewModel : BaseViewModel
    {
        public ObservableCollection<Reservation> Reservations { get; set; }
        public ObservableCollection<Client> Clients { get; set; }
        public ObservableCollection<Room> Rooms { get; set; }

        private Reservation _selectedReservation = new Reservation
        {
            DateDebut = DateTime.Today,
            DateFin = DateTime.Today.AddDays(1)
        };

        public Reservation SelectedReservation
        {
            get => _selectedReservation;
            set { _selectedReservation = value; OnPropertyChanged(); }
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ClearCommand { get; }

        public ReservationViewModel()
        {
            Reservations = new ObservableCollection<Reservation>();
            Clients = new ObservableCollection<Client>();
            Rooms = new ObservableCollection<Room>();

            LoadData();

            AddCommand = new RelayCommand(_ => AddReservation());
            DeleteCommand = new RelayCommand(_ => DeleteReservation(), _ => SelectedReservation?.Id > 0);
            ClearCommand = new RelayCommand(_ => Clear());
        }

        private void LoadData()
        {
            using var db = new HotelDbContext();

            Reservations.Clear();
            foreach (var r in db.Reservations
                                .Include(r => r.Client)
                                .Include(r => r.Room))
                Reservations.Add(r);

            Clients.Clear();
            foreach (var c in db.Clients)
                Clients.Add(c);

            Rooms.Clear();
            foreach (var r in db.Rooms.Where(r => r.IsAvailable))
                Rooms.Add(r);
        }

        private void AddReservation()
        {
            using var db = new HotelDbContext();

            // Marquer la chambre comme indisponible
            var room = db.Rooms.First(r => r.Id == SelectedReservation.RoomId);
            room.IsAvailable = false;

            db.Reservations.Add(SelectedReservation);
            db.SaveChanges();

            LoadData();
            Clear();
            System.Windows.MessageBox.Show(
    "Réservation ajoutée avec succès ✔",
    "Succès",
    System.Windows.MessageBoxButton.OK,
    System.Windows.MessageBoxImage.Information);

        }

        private void DeleteReservation()
        {
            var result = System.Windows.MessageBox.Show(
                "Voulez-vous vraiment supprimer cette réservation ?",
                "Confirmation",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Warning);

            if (result != System.Windows.MessageBoxResult.Yes)
                return;

            using var db = new HotelDbContext();

            var reservation = db.Reservations
                .Include(r => r.Room)
                .First(r => r.Id == SelectedReservation.Id);

            reservation.Room!.IsAvailable = true;

            db.Reservations.Remove(reservation);
            db.SaveChanges();

            LoadData();
            Clear();

            System.Windows.MessageBox.Show(
                "Réservation supprimée avec succès ✔",
                "Succès",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information);
        }


        private void Clear()
        {
            SelectedReservation = new Reservation
            {
                DateDebut = DateTime.Today,
                DateFin = DateTime.Today.AddDays(1)
            };
        }
    }
}
