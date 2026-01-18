using Microsoft.EntityFrameworkCore;

namespace Hotel_registration_system.Web.Models.Data
{
    public class HotelDbcontext:DbContext
    {
        public HotelDbcontext(DbContextOptions<HotelDbcontext> options) : base(options)
        {

        }
        public DbSet<HotelRegistration> HotelRegistrations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<HotelRegistration>().HasData(
               new HotelRegistration { Id = 1, Username = "Rahul", Email = "rahuljadhav@2600gmail.com", Password = "123@32", RoomType = "single", PricePernight = 2000, CheckInDate ="2025-02-20", CheckOutDate = "2025-02-21" }

                );


        }
    }
}
