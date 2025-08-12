using Microsoft.EntityFrameworkCore;

namespace SistemaHotel.Guest
{
    public class GuestsDbContext : DbContext
    {
        public GuestsDbContext(DbContextOptions<GuestsDbContext> options)
            : base(options)
        {

        } 

        public DbSet<Guests> Guest { get; set; }
    }
}
