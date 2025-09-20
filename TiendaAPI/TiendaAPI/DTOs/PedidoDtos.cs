using System.ComponentModel.DataAnnotations;

namespace TiendaAPI.DTOs
{
    public class PedidoDto
    {
        public int Id { get; set; }
        public string NumeroOrden { get; set; } = string.Empty;
        public DateTime FechaPedido { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string? Observaciones { get; set; }
        public string UsuarioEmail { get; set; } = string.Empty;
        public List<DetallePedidoDto> Detalles { get; set; } = new List<DetallePedidoDto>();
    }

    public class CreatePedidoDto
    {
        [StringLength(1000)]
        public string? Observaciones { get; set; }

        [Required]
        public List<CreateDetallePedidoDto> Detalles { get; set; } = new List<CreateDetallePedidoDto>();
    }

    public class DetallePedidoDto
    {
        public int Id { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public string ProductoNombre { get; set; } = string.Empty;
    }

    public class CreateDetallePedidoDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int ProductoId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }
    }
}