using BitCoraAPI.Data;
using BitCoraAPI.DTOs.Prestamos;
using BitCoraAPI.Models;

using Microsoft.EntityFrameworkCore;

namespace BitCoraAPI.Services;

public class PrestamoService : IPrestamoService
{
    private readonly BibliotecaDbContext _context;

    public PrestamoService(BibliotecaDbContext context)
    {
        _context = context;
    }

    public async Task<List<PrestamoDto>> GetAllAsync()
    {
        var fechaActual = DateTime.Now;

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
                FechaDevolucionMaxima = x.FechaDevolucionMaxima,
                FechaEntregaReal = x.FechaEntregaReal,
                Estado = x.Estado,
                Alerta = x.Estado == "Devuelto" ? "Devuelto" :
                         EF.Functions.DateDiffDay(fechaActual, x.FechaDevolucionMaxima) < 0 ? "Vencido" :
                         EF.Functions.DateDiffDay(fechaActual, x.FechaDevolucionMaxima) <= 3 ? "Vence pronto" : "Vigente"
            })
            .ToListAsync();
    }

    public async Task<PrestamoDto?> GetByIdAsync(int id)
    {
        var fechaActual = DateTime.Now;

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
                FechaDevolucionMaxima = x.FechaDevolucionMaxima,
                FechaEntregaReal = x.FechaEntregaReal,
                Estado = x.Estado,

                Alerta = x.Estado == "Devuelto" ? "Devuelto" :
                         EF.Functions.DateDiffDay(fechaActual, x.FechaDevolucionMaxima) < 0 ? "Vencido" :
                         EF.Functions.DateDiffDay(fechaActual, x.FechaDevolucionMaxima) <= 3 ? "Vence pronto" : "Vigente"
            })
            .FirstOrDefaultAsync();
    }

    public async Task<PrestamoDto> CreateAsync(CreatePrestamoDto dto)
    {
        var libro = await _context.Libros
            .FirstOrDefaultAsync(x => x.Id == dto.LibroId);

        if (libro == null)
            throw new Exception("Libro no existe");

        if (libro.Stock <= 0)
            throw new Exception("Sin stock disponible");

        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(x => x.Id == dto.UsuarioId);

        if (usuario == null)
            throw new Exception("Usuario no existe");

        libro.Stock--;

        var fechaMaxima = dto.FechaDevolucionMaxima;

        if (fechaMaxima < DateTime.Now.Date)
        {
            fechaMaxima = DateTime.Now.AddDays(7);
        }

        if (fechaMaxima > DateTime.Now.AddDays(21))
        {
            fechaMaxima = DateTime.Now.AddDays(21);
        }

        var prestamo = new Prestamo
        {
            LibroId = dto.LibroId,

            UsuarioId = dto.UsuarioId,

            FechaPrestamo = DateTime.Now,

            FechaDevolucionMaxima = fechaMaxima,

            Estado = "Entregado",

            FechaCreacion = DateTime.Now
        };

        _context.Prestamos.Add(prestamo);

        await _context.SaveChangesAsync();

        return await GetByIdAsync(prestamo.Id) ?? throw new Exception();
    }

    public async Task<bool> DevolverAsync(int id)
    {
        var prestamo = await _context.Prestamos
            .Include(x => x.Libro)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (prestamo == null)
            return false;

        if (prestamo.Estado == "Devuelto")
            return false;

        prestamo.Estado = "Devuelto";
        prestamo.FechaEntregaReal = DateTime.Now;
        prestamo.Libro!.Stock++;

        await _context.SaveChangesAsync();

        return true;
    }
    public async Task<List<LibroResenableDto>>
    GetLibrosResenablesAsync(
        int usuarioId)
    {
        var librosResenados =
            await _context.Resenas
                .Where(x =>
                    x.UsuarioId == usuarioId)
                .Select(x =>
                    x.LibroId)
                .ToListAsync();

        return await _context.Prestamos
            .Include(x => x.Libro)

            .Where(x =>
                x.UsuarioId == usuarioId &&
                !librosResenados.Contains(
                    x.LibroId))

            .Select(x =>
                new LibroResenableDto
                {
                    LibroId = x.LibroId,

                    Titulo = x.Libro!.Titulo
                })

            .Distinct()

            .ToListAsync();
    }
}