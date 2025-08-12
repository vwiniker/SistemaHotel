using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaHotel.Payment
{
    public class Payments
    {
        public int Id { get; set; }
        public string NombreHuesped { get; set; }
        public string MetodoPago { get; set; }
        [Column(TypeName = "decimal(18,4)")]
        public decimal Monto { get; set; }
    }
}
