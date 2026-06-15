using BitCoraAPI.Data;
using BitCoraAPI.DTOs.Resenas;
using BitCoraAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BitCoraAPI.Services
{
    public class ResenaService : IResenaService
    {
        private readonly BibliotecaDbContext _context;

        public ResenaService(
            BibliotecaDbContext context)
        {
            _context = context;
        }

        public async Task<List<ResenaDto>>
            GetAllAsync()
        {
            return await _context.Resenas
                .Include(x => x.Libro)
                .Include(x => x.Usuario)
                .Select(x => new ResenaDto
                {
                    Id = x.Id,

                    LibroId = x.LibroId,

                    Libro = x.Libro!.Titulo,

                    UsuarioId = x.UsuarioId,

                    Usuario =
                        x.Usuario!.NombreCompleto,

                    Comentario =
                        x.Comentario,

                    Estrellas =
                        x.Estrellas,

                    Fecha = x.Fecha
                })
                .ToListAsync();
        }

        public async Task<ResenaDto?>
            GetByIdAsync(int id)
        {
            return await _context.Resenas
                .Include(x => x.Libro)
                .Include(x => x.Usuario)
                .Where(x => x.Id == id)
                .Select(x => new ResenaDto
                {
                    Id = x.Id,

                    LibroId = x.LibroId,

                    Libro = x.Libro!.Titulo,

                    UsuarioId = x.UsuarioId,

                    Usuario =
                        x.Usuario!.NombreCompleto,

                    Comentario =
                        x.Comentario,

                    Estrellas =
                        x.Estrellas,

                    Fecha = x.Fecha
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<ResenaDto>>
            GetByLibroAsync(int libroId)
        {
            return await _context.Resenas
                .Include(x => x.Usuario)
                .Where(x =>
                    x.LibroId == libroId)
                .Select(x => new ResenaDto
                {
                    Id = x.Id,

                    LibroId = x.LibroId,

                    UsuarioId = x.UsuarioId,

                    Usuario =
                        x.Usuario!.NombreCompleto,

                    Comentario =
                        x.Comentario,

                    Estrellas =
                        x.Estrellas,

                    Fecha = x.Fecha
                })
                .ToListAsync();
        }

        public async Task<ResenaDto>
    CreateAsync(
        CreateResenaDto dto,
        int usuarioId)
        {
            if (dto.Estrellas < 1 ||
                dto.Estrellas > 5)
            {
                throw new Exception(
                    "Las estrellas deben estar entre 1 y 5");
            }

            var tuvoPrestamo =
                await _context.Prestamos
                    .AnyAsync(x =>
                        x.UsuarioId == usuarioId &&
                        x.LibroId == dto.LibroId);

            if (!tuvoPrestamo)
            {
                throw new Exception(
                    "El usuario no ha leído este libro");
            }

            var existeResena =
                await _context.Resenas
                    .AnyAsync(x =>
                        x.UsuarioId == usuarioId &&
                        x.LibroId == dto.LibroId);

            if (existeResena)
            {
                throw new Exception(
                    "Ya existe una reseña para este libro");
            }

            var resena =
                new Resena
                {
                    LibroId = dto.LibroId,
                    UsuarioId = usuarioId,
                    Comentario = dto.Comentario,
                    Estrellas = dto.Estrellas,
                    Fecha = DateTime.Now
                };

            _context.Resenas.Add(resena);

            await _context.SaveChangesAsync();

            return await GetByIdAsync(
                resena.Id)
                ?? throw new Exception();
        }

        public async Task<bool>
            DeleteAsync(int id)
        {
            var resena =
                await _context.Resenas
                    .FirstOrDefaultAsync(x =>
                        x.Id == id);

            if (resena == null)
                return false;

            _context.Resenas.Remove(resena);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}