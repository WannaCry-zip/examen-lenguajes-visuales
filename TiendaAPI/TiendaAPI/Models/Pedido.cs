using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaAPI.Models
{
    public class Pedido
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string NumeroOrden { get; set; } = string.Empty;

        public DateTime FechaPedido { get; set; } = DateTime.UtcNow;

        [Required]
        [Column(TypeName = "decimal(12,2)")]
        public decimal Total { get; set; }

        [Required]
        [StringLength(50)]
        public string Estado { get; set; } = "Pendiente";

        [StringLength(1000)]
        public string? Observaciones { get; set; }

        // Foreign Key
        [Required]
        public int UsuarioId { get; set; }

        // Navegación
        public virtual Usuario Usuario { get; set; } = null!;

        // Relación 1:N con DetallePedido
        public virtual ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
    }
}
