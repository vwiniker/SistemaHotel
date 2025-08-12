using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaHotel.Payment
{
    public class PaymentsDbContext : DbContext
    {
        public PaymentsDbContext(DbContextOptions<PaymentsDbContext> pickups)
            : base(pickups)
        {

        }

        public DbSet<Payments> Payments { get; set; }
    }
}
