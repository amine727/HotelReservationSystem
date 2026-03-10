using Microsoft.EntityFrameworkCore;
using HotelReservationSystem.Models;

namespace HotelReservationSystem.Data
{
    public class HotelDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Client> Clients => Set<Client>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<Reservation> Reservations => Set<Reservation>();

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            var cs = "server=localhost;port=3306;database=hotel_db;user=root;password=;SslMode=None";
            options.UseMySql(cs, ServerVersion.AutoDetect(cs));
        }
    }
}
