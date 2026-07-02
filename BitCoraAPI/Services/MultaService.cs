using BitCoraAPI.Data;
using BitCoraAPI.DTOs.Multas;
using BitCoraAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BitCoraAPI.Services
{
    public class MultaService : IMultaService
    {
        private readonly BibliotecaDbContext _context;

        public MultaService(BibliotecaDbContext context)
        {
            _context = context;
        }

        public async Task<List<MultaDto>> GetAllAsync()
        {
            return await _context.Multas
                .Include(x => x.Usuario)
                .Include(x => x.Prestamo)
                    .ThenInclude(x => x.Libro)
                .Select(x => new MultaDto
                {
                    Id = x.Id,
                    PrestamoId = x.PrestamoId,
                    UsuarioId = x.UsuarioId,
                    Usuario = x.Usuario!.NombreCompleto,

                    LibroId = x.Prestamo!.LibroId,
                    Libro = x.Prestamo!.Libro!.Titulo,

                    Monto = x.Monto,
                    Motivo = x.Motivo,
                    Estado = x.Estado,
                    FechaEmision = x.FechaEmision
                })
                .ToListAsync();
        }

        public async Task<MultaDto?> GetByIdAsync(int id)
        {
            return await _context.Multas
                .Include(x => x.Usuario)
                .Include(x => x.Prestamo)
                    .ThenInclude(x => x.Libro)
                .Where(x => x.Id == id)
                .Select(x => new MultaDto
                {
                    Id = x.Id,
                    PrestamoId = x.PrestamoId,
                    UsuarioId = x.UsuarioId,
                    Usuario = x.Usuario!.NombreCompleto,

                    LibroId = x.Prestamo!.LibroId,
                    Libro = x.Prestamo!.Libro!.Titulo,

                    Monto = x.Monto,
                    Motivo = x.Motivo,
                    Estado = x.Estado,
                    FechaEmision = x.FechaEmision
                })
                .FirstOrDefaultAsync();
        }

        public async Task<MultaDto> CreateAsync(CreateMultaDto dto)
        {
            var multa = new Multa
            {
                PrestamoId = dto.PrestamoId,

                UsuarioId = dto.UsuarioId,

                Monto = dto.Monto,

                Motivo = dto.Motivo,

                Estado = "Pendiente",

                FechaEmision = DateTime.Now
            };

            _context.Multas.Add(multa);

            await _context.SaveChangesAsync();

            return await GetByIdAsync(multa.Id)
                   ?? throw new Exception();
        }

        public async Task<bool> MarcarPagadaAsync(int id)
        {
            var multa =
                await _context.Multas
                    .Include(x => x.Prestamo)
                    .ThenInclude(x => x!.Libro)
                    .FirstOrDefaultAsync(x =>
                        x.Id == id);

            if (multa == null)
                return false;

            multa.Estado = "Pagada";

            var prestamo = multa.Prestamo;

            if (prestamo != null &&
                prestamo.Estado != "Devuelto")
            {
                prestamo.Estado = "Devuelto";

                prestamo.FechaEntregaReal =
                    DateTime.Now;

                prestamo.Libro!.Stock++;
            }

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var multa =
                await _context.Multas
                    .FirstOrDefaultAsync(x =>
                        x.Id == id);

            if (multa == null)
                return false;

            _context.Multas.Remove(multa);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
