using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TiendaAPI.Data;
using TiendaAPI.DTOs;
using TiendaAPI.Models;

namespace TiendaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PedidosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PedidosController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PedidoDto>>> GetPedidos(
            [FromQuery] string? estado = null,
            [FromQuery] DateTime? fechaDesde = null,
            [FromQuery] DateTime? fechaHasta = null)
        {
            var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            var query = _context.Pedidos
                .Include(p => p.Usuario)
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Producto)
                .Where(p => p.UsuarioId == usuarioId)
                .AsQueryable();

            if (!string.IsNullOrEmpty(estado))
            {
                query = query.Where(p => p.Estado.ToLower() == estado.ToLower());
            }

            if (fechaDesde.HasValue)
            {
                query = query.Where(p => p.FechaPedido >= fechaDesde.Value);
            }

            if (fechaHasta.HasValue)
            {
                query = query.Where(p => p.FechaPedido <= fechaHasta.Value);
            }

            var pedidos = await query
                .OrderByDescending(p => p.FechaPedido)
                .Select(p => new PedidoDto
                {
                    Id = p.Id,
                    NumeroOrden = p.NumeroOrden,
                    FechaPedido = p.FechaPedido,
                    Total = p.Total,
                    Estado = p.Estado,
                    Observaciones = p.Observaciones,
                    UsuarioEmail = p.Usuario.Email,
                    Detalles = p.Detalles.Select(d => new DetallePedidoDto
                    {
                        Id = d.Id,
                        Cantidad = d.Cantidad,
                        PrecioUnitario = d.PrecioUnitario,
                        Subtotal = d.Subtotal,
                        ProductoNombre = d.Producto.Nombre
                    }).ToList()
                })
                .ToListAsync();

            return Ok(pedidos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PedidoDto>> GetPedido(int id)
        {
            var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            var pedido = await _context.Pedidos
                .Include(p => p.Usuario)
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Producto)
                .Where(p => p.Id == id && p.UsuarioId == usuarioId)
                .Select(p => new PedidoDto
                {
                    Id = p.Id,
                    NumeroOrden = p.NumeroOrden,
                    FechaPedido = p.FechaPedido,
                    Total = p.Total,
                    Estado = p.Estado,
                    Observaciones = p.Observaciones,
                    UsuarioEmail = p.Usuario.Email,
                    Detalles = p.Detalles.Select(d => new DetallePedidoDto
                    {
                        Id = d.Id,
                        Cantidad = d.Cantidad,
                        PrecioUnitario = d.PrecioUnitario,
                        Subtotal = d.Subtotal,
                        ProductoNombre = d.Producto.Nombre
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (pedido == null)
            {
                return NotFound(new { message = "Pedido no encontrado" });
            }

            return Ok(pedido);
        }

        [HttpPost]
        public async Task<ActionResult<PedidoDto>> CreatePedido(CreatePedidoDto createDto)
        {
            var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            if (!createDto.Detalles.Any())
            {
                return BadRequest(new { message = "El pedido debe tener al menos un detalle" });
            }

            // Verificar productos y stock
            var productosIds = createDto.Detalles.Select(d => d.ProductoId).ToList();
            var productos = await _context.Productos
                .Where(p => productosIds.Contains(p.Id) && p.Activo)
                .ToListAsync();

            if (productos.Count != productosIds.Count)
            {
                return BadRequest(new { message = "Algunos productos no existen o están inactivos" });
            }

            // Verificar stock disponible
            foreach (var detalle in createDto.Detalles)
            {
                var producto = productos.First(p => p.Id == detalle.ProductoId);
                if (producto.Stock < detalle.Cantidad)
                {
                    return BadRequest(new { message = $"Stock insuficiente para el producto {producto.Nombre}" });
                }
            }

            // Crear pedido
            var pedido = new Pedido
            {
                NumeroOrden = GenerarNumeroOrden(),
                FechaPedido = DateTime.UtcNow,
                Estado = "Pendiente",
                Observaciones = createDto.Observaciones,
                UsuarioId = usuarioId,
                Total = 0
            };

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();

            // Crear detalles
            decimal total = 0;
            foreach (var detalleDto in createDto.Detalles)
            {
                var producto = productos.First(p => p.Id == detalleDto.ProductoId);
                var subtotal = producto.Precio * detalleDto.Cantidad;

                var detalle = new DetallePedido
                {
                    PedidoId = pedido.Id,
                    ProductoId = detalleDto.ProductoId,
                    Cantidad = detalleDto.Cantidad,
                    PrecioUnitario = producto.Precio,
                    Subtotal = subtotal
                };

                _context.DetallesPedido.Add(detalle);

                // Actualizar stock
                producto.Stock -= detalleDto.Cantidad;
                total += subtotal;
            }

            pedido.Total = total;
            await _context.SaveChangesAsync();

            // Obtener pedido completo para respuesta
            var pedidoCompleto = await _context.Pedidos
                .Include(p => p.Usuario)
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Producto)
                .Where(p => p.Id == pedido.Id)
                .Select(p => new PedidoDto
                {
                    Id = p.Id,
                    NumeroOrden = p.NumeroOrden,
                    FechaPedido = p.FechaPedido,
                    Total = p.Total,
                    Estado = p.Estado,
                    Observaciones = p.Observaciones,
                    UsuarioEmail = p.Usuario.Email,
                    Detalles = p.Detalles.Select(d => new DetallePedidoDto
                    {
                        Id = d.Id,
                        Cantidad = d.Cantidad,
                        PrecioUnitario = d.PrecioUnitario,
                        Subtotal = d.Subtotal,
                        ProductoNombre = d.Producto.Nombre
                    }).ToList()
                })
                .FirstAsync();

            return CreatedAtAction(nameof(GetPedido), new { id = pedido.Id }, pedidoCompleto);
        }

        [HttpPut("{id}/estado")]
        public async Task<IActionResult> UpdateEstadoPedido(int id, [FromBody] string nuevoEstado)
        {
            var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            var pedido = await _context.Pedidos
                .FirstOrDefaultAsync(p => p.Id == id && p.UsuarioId == usuarioId);

            if (pedido == null)
            {
                return NotFound(new { message = "Pedido no encontrado" });
            }

            var estadosValidos = new[] { "Pendiente", "Procesando", "Enviado", "Entregado", "Cancelado" };
            if (!estadosValidos.Contains(nuevoEstado))
            {
                return BadRequest(new { message = "Estado no válido", estadosValidos });
            }

            // Solo permitir ciertas transiciones
            if (pedido.Estado == "Entregado" || pedido.Estado == "Cancelado")
            {
                return BadRequest(new { message = "No se puede modificar un pedido entregado o cancelado" });
            }

            pedido.Estado = nuevoEstado;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Estado actualizado correctamente", estado = nuevoEstado });
        }

        private string GenerarNumeroOrden()
        {
            var random = new Random().Next(100000, 999999);
            var day = DateTime.UtcNow.Day.ToString("00");
            return $"ORD{day}{random}";
        }
    }
}