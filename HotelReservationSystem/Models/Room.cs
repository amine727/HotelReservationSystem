namespace HotelReservationSystem.Models
{
    public class Room
    {
        public int Id { get; set; }
        public string Numero { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public decimal Prix { get; set; }
        public bool IsAvailable { get; set; }
    }
}
