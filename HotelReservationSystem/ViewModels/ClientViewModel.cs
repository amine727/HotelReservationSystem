using HotelReservationSystem.Data;
using HotelReservationSystem.Models;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace HotelReservationSystem.ViewModels
{
    public class ClientViewModel : BaseViewModel
    {
        public ObservableCollection<Client> Clients { get; set; }

        private Client _selectedClient = new Client();
        public Client SelectedClient
        {
            get => _selectedClient;
            set { _selectedClient = value; OnPropertyChanged(); }
        }

        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ClearCommand { get; }

        public ClientViewModel()
        {
            Clients = new ObservableCollection<Client>();
            LoadClients();

            AddCommand = new RelayCommand(_ => AddClient());
            UpdateCommand = new RelayCommand(_ => UpdateClient(), _ => SelectedClient?.Id > 0);
            DeleteCommand = new RelayCommand(_ => DeleteClient(), _ => SelectedClient?.Id > 0);
            ClearCommand = new RelayCommand(_ => SelectedClient = new Client());
        }

        private void LoadClients()
        {
            using var db = new HotelDbContext();
            Clients.Clear();
            foreach (var c in db.Clients.ToList())
                Clients.Add(c);
        }

        private void AddClient()
        {
            using var db = new HotelDbContext();
            db.Clients.Add(SelectedClient);
            db.SaveChanges();
            LoadClients();
            SelectedClient = new Client();
            System.Windows.MessageBox.Show(
    "Client ajouté avec succès ✔",
    "Succès",
    System.Windows.MessageBoxButton.OK,
    System.Windows.MessageBoxImage.Information);

        }

        private void UpdateClient()
        {
            using var db = new HotelDbContext();
            db.Clients.Update(SelectedClient);
            db.SaveChanges();

            LoadClients();

            System.Windows.MessageBox.Show(
                "Client modifié avec succès ✔",
                "Succès",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information);
        }

        private void DeleteClient()
        {
            var result = System.Windows.MessageBox.Show(
                "Voulez-vous vraiment supprimer ce client ?",
                "Confirmation",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Warning);

            if (result != System.Windows.MessageBoxResult.Yes)
                return;

            using var db = new HotelDbContext();
            db.Clients.Remove(SelectedClient);
            db.SaveChanges();

            LoadClients();
            SelectedClient = new Client();

            System.Windows.MessageBox.Show(
                "Client supprimé avec succès ✔",
                "Succès",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information);
        }

    }
}
