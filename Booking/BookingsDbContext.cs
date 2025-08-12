using Microsoft.EntityFrameworkCore;

namespace SistemaHotel.Booking
{
    public class BookingsDbContext : DbContext
    {
        public BookingsDbContext(DbContextOptions<BookingsDbContext> choises)
            : base(choises)
        {

        }

        public DbSet<Bookings> Bookings { get; set; }
    }
}
