using BitCoraAPI.Data;
using BitCoraAPI.DTOs.Prestamos;
using BitCoraAPI.Models;

using Microsoft.EntityFrameworkCore;

namespace BitCoraAPI.Services;

public class PrestamoService : IPrestamoService
{
    private readonly BibliotecaDbContext _context;

    public PrestamoService(
        BibliotecaDbContext context)
    {
        _context = context;
    }

    public async Task<List<PrestamoDto>>
        GetAllAsync()
    {
        return await _context.Prestamos
            .Include(x => x.Libro)
            .Include(x => x.Usuario)
            .Select(x => new PrestamoDto
            {
                Id = x.Id,

                LibroId = x.LibroId,

                Libro = x.Libro!.Titulo,

                UsuarioId = x.UsuarioId,

                Usuario = x.Usuario!.NombreCompleto,

                FechaPrestamo = x.FechaPrestamo,

                FechaDevolucionMaxima =
                    x.FechaDevolucionMaxima,

                FechaEntregaReal =
                    x.FechaEntregaReal,

                Estado = x.Estado
            })
            .ToListAsync();
    }

    public async Task<PrestamoDto?>
        GetByIdAsync(int id)
    {
        return await _context.Prestamos
            .Include(x => x.Libro)
            .Include(x => x.Usuario)
            .Where(x => x.Id == id)
            .Select(x => new PrestamoDto
            {
                Id = x.Id,

                LibroId = x.LibroId,

                Libro = x.Libro!.Titulo,

                UsuarioId = x.UsuarioId,

                Usuario = x.Usuario!.NombreCompleto,

                FechaPrestamo = x.FechaPrestamo,

                FechaDevolucionMaxima =
                    x.FechaDevolucionMaxima,

                FechaEntregaReal =
                    x.FechaEntregaReal,

                Estado = x.Estado
            })
            .FirstOrDefaultAsync();
    }

    public async Task<PrestamoDto>
        CreateAsync(CreatePrestamoDto dto)
    {
        var libro =
            await _context.Libros
                .FirstOrDefaultAsync(x =>
                    x.Id == dto.LibroId);

        if (libro == null)
            throw new Exception(
                "Libro no existe");

        if (libro.Stock <= 0)
            throw new Exception(
                "Sin stock disponible");

        var usuario =
            await _context.Usuarios
                .FirstOrDefaultAsync(x =>
                    x.Id == dto.UsuarioId);

        if (usuario == null)
            throw new Exception(
                "Usuario no existe");

        libro.Stock--;

        var prestamo =
            new Prestamo
            {
                LibroId = dto.LibroId,

                UsuarioId = dto.UsuarioId,

                FechaPrestamo = DateTime.Now,

                FechaDevolucionMaxima =
                    DateTime.Now.AddDays(7),

                Estado = "Entregado",

                FechaCreacion = DateTime.Now
            };

        _context.Prestamos.Add(prestamo);

        await _context.SaveChangesAsync();

        return await GetByIdAsync(
            prestamo.Id)
            ?? throw new Exception();
    }

    public async Task<bool>
        DevolverAsync(int id)
    {
        var prestamo =
            await _context.Prestamos
                .Include(x => x.Libro)
                .FirstOrDefaultAsync(x =>
                    x.Id == id);

        if (prestamo == null)
            return false;

        if (prestamo.Estado ==
            "Devuelto")
            return false;

        prestamo.Estado =
            "Devuelto";

        prestamo.FechaEntregaReal =
            DateTime.Now;

        prestamo.Libro!.Stock++;

        await _context.SaveChangesAsync();

        return true;
    }
}