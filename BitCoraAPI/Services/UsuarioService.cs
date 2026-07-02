using AutoMapper;

using BitCoraAPI.Data;
using BitCoraAPI.DTOs.Usuarios;
using BitCoraAPI.Models;

using Microsoft.EntityFrameworkCore;

namespace BitCoraAPI.Services;

public class UsuarioService : IUsuarioService
{
    private readonly BibliotecaDbContext _context;

    private readonly IMapper _mapper;

    public UsuarioService(
        BibliotecaDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<UsuarioDto>>
        GetAllAsync()
    {
        var usuarios =
        await _context.Usuarios
            .OrderByDescending(x => x.Estado)
            .ThenBy(x => x.NombreCompleto)
            .ToListAsync();

        return _mapper.Map<List<UsuarioDto>>(
            usuarios);
    }

    public async Task<UsuarioDto?>
        GetByIdAsync(int id)
    {
        var usuario =
            await _context.Usuarios
                .FirstOrDefaultAsync(x =>
                    x.Id == id);

        if (usuario == null)
            return null;

        return _mapper.Map<UsuarioDto>(
            usuario);
    }

    public async Task<UsuarioDto>
        CreateAsync(CreateUsuarioDto dto)
    {
        var exists =
            await _context.Usuarios
                .AnyAsync(x =>
                    x.Correo == dto.Correo);

        if (exists)
            throw new Exception(
                "Correo ya registrado");

        var usuario =
            new Usuario
            {
                NombreCompleto = dto.NombreCompleto,
                Correo = dto.Correo,

                PasswordHash =
                    BCrypt.Net.BCrypt.HashPassword(
                        dto.Password),

                Rol = dto.Rol,

                Telefono = dto.Telefono,

                Direccion = dto.Direccion,

                Estado = true,

                FechaRegistro = DateTime.Now
            };

        _context.Usuarios.Add(usuario);

        await _context.SaveChangesAsync();

        return _mapper.Map<UsuarioDto>(
            usuario);
    }

    public async Task<bool>
        UpdateAsync(
            int id,
            UpdateUsuarioDto dto)
    {
        var usuario =
            await _context.Usuarios
                .FirstOrDefaultAsync(x =>
                    x.Id == id);

        if (usuario == null)
            return false;

        usuario.NombreCompleto =
            dto.NombreCompleto;

        usuario.Correo =
            dto.Correo;

        usuario.Rol =
            dto.Rol;

        usuario.Telefono =
            dto.Telefono;

        usuario.Direccion =
            dto.Direccion;

        usuario.Estado =
            dto.Estado;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool>
    DeleteAsync(int id)
    {
        var usuario =
            await _context.Usuarios
                .FirstOrDefaultAsync(x =>
                    x.Id == id);

        if (usuario == null)
            return false;

        usuario.Estado = false;

        await _context.SaveChangesAsync();

        return true;
    }
    public async Task<PerfilUsuarioDto?>
GetPerfilAsync(int usuarioId)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(x => x.Id == usuarioId);

        if (usuario == null)
            return null;

        return new PerfilUsuarioDto
        {
            NombreCompleto = usuario.NombreCompleto,
            Correo = usuario.Correo,
            Telefono = usuario.Telefono,
            Direccion = usuario.Direccion
        };
    }
    public async Task<bool>
ActualizarPerfilAsync(
    int usuarioId,
    ActualizarPerfilDto dto)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(x => x.Id == usuarioId);

        if (usuario == null)
            return false;

        usuario.NombreCompleto = dto.NombreCompleto;
        usuario.Telefono = dto.Telefono;
        usuario.Direccion = dto.Direccion;

        await _context.SaveChangesAsync();

        return true;
    }
    public async Task<bool>
CambiarPasswordAsync(
    int usuarioId,
    CambiarPasswordDto dto)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(x => x.Id == usuarioId);

        if (usuario == null)
            return false;

        var passwordCorrecta =
            BCrypt.Net.BCrypt.Verify(
                dto.PasswordActual,
                usuario.PasswordHash);

        if (!passwordCorrecta)
            return false;

        usuario.PasswordHash =
            BCrypt.Net.BCrypt.HashPassword(
                dto.PasswordNueva);

        await _context.SaveChangesAsync();

        return true;
    }
}