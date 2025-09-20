using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TiendaAPI.Models;

namespace TiendaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsuariosController : ControllerBase
    {
        private readonly UserManager<Usuario> _userManager;

        public UsuariosController(UserManager<Usuario> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet("perfil")]
        public async Task<ActionResult> GetPerfil()
        {
            var usuarioId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var usuario = await _userManager.FindByIdAsync(usuarioId);

            if (usuario == null)
            {
                return NotFound(new { message = "Usuario no encontrado" });
            }

            return Ok(new
            {
                id = usuario.Id,
                email = usuario.Email,
                nombre = usuario.Nombre,
                apellido = usuario.Apellido,
                fechaCreacion = usuario.FechaCreacion
            });
        }

        [HttpPut("perfil")]
        public async Task<IActionResult> UpdatePerfil([FromBody] dynamic updateData)
        {
            var usuarioId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var usuario = await _userManager.FindByIdAsync(usuarioId);

            if (usuario == null)
            {
                return NotFound(new { message = "Usuario no encontrado" });
            }

            // Actualizar campos permitidos
            if (updateData.nombre != null)
                usuario.Nombre = updateData.nombre;

            if (updateData.apellido != null)
                usuario.Apellido = updateData.apellido;

            var result = await _userManager.UpdateAsync(usuario);
            if (!result.Succeeded)
            {
                return BadRequest(new { message = "Error al actualizar perfil", errors = result.Errors });
            }

            return Ok(new { message = "Perfil actualizado correctamente" });
        }
    }
}
