using BitCoraAPI.Models;

namespace BitCoraAPI.Services;

public interface IJwtService
{
    string GenerateToken(Usuario usuario);
}