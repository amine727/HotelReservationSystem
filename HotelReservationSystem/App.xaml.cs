using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using HotelReservationSystem.Data;
using HotelReservationSystem.Models;

namespace HotelReservationSystem
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            SeedAdminUser();
        }

        private static void SeedAdminUser()
        {
            using var db = new HotelDbContext();

            // ✅ Si tu utilises les migrations EF Core, laisse ça :
            db.Database.Migrate();

            if (!db.Users.Any())
            {
                db.Users.Add(new User
                {
                    Username = "admin",
                    Password = "1234"
                });

                db.SaveChanges();
            }
        }
    }
}
