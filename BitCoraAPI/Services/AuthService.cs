using BitCoraAPI.Data;
using BitCoraAPI.DTOs;
using BitCoraAPI.DTOs.Auth;

using Microsoft.EntityFrameworkCore;

namespace BitCoraAPI.Services;

public class AuthService : IAuthService
{
    private readonly BibliotecaDbContext _context;

    private readonly IJwtService _jwtService;

    public AuthService(
        BibliotecaDbContext context,
        IJwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    public async Task<LoginResponseDto?>
        LoginAsync(LoginRequestDto dto)
    {
        var usuario =
            await _context.Usuarios
                .FirstOrDefaultAsync(x =>
                    x.Correo == dto.Correo);

        if (usuario == null)
            return null;

        var valid = BCrypt.Net.BCrypt.Verify(dto.Password,usuario.PasswordHash);

        if (!valid)
            return null;

        var token =
            _jwtService.GenerateToken(usuario);

        return new LoginResponseDto
        {
            Id = usuario.Id,
            NombreCompleto =
                usuario.NombreCompleto,

            Correo = usuario.Correo,

            Rol = usuario.Rol,

            Token = token
        };
    }
}