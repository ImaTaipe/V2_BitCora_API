using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using BitCoraAPI.Helpers;
using BitCoraAPI.Models;

using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BitCoraAPI.Services;

public class JwtService : IJwtService
{
    private readonly JwtSettings _settings;

    public JwtService(
        IOptions<JwtSettings> settings)
    {
        _settings = settings.Value;
    }

    public string GenerateToken(
        Usuario usuario)
    {
        var claims = new[]
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                usuario.Id.ToString()),

            new Claim(
                ClaimTypes.Name,
                usuario.NombreCompleto),

            new Claim(
                ClaimTypes.Email,
                usuario.Correo),

            new Claim(
                ClaimTypes.Role,
                usuario.Rol)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_settings.Key));

        var credentials =
            new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

        var token =
            new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                expires: DateTime.Now.AddMinutes(
                    _settings.ExpireMinutes),
                signingCredentials: credentials);

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}