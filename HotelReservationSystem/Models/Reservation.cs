using System;

namespace HotelReservationSystem.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        public int ClientId { get; set; }
        public int RoomId { get; set; }

        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }

        // Navigation (optionnel mais utile)
        public Client? Client { get; set; }
        public Room? Room { get; set; }
    }
}
