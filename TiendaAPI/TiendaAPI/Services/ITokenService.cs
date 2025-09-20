using TiendaAPI.Models;

namespace TiendaAPI.Services
{
    public interface ITokenService
    {
        string GenerateToken(Usuario usuario);
    }
}