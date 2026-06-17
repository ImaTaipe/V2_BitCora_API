using BitCoraAPI.Data;
using BitCoraAPI.DTOs.Dashboard;
using Microsoft.EntityFrameworkCore;

namespace BitCoraAPI.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly BibliotecaDbContext _context;

        public DashboardService(BibliotecaDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardAdminDto> GetDashboardAdminAsync()
        {
            var topLibros = await _context.Prestamos.Include(x => x.Libro).GroupBy(x => x.Libro!.Titulo).OrderByDescending(x => x.Count()).Take(5).Select(x => $"{x.Key} ({x.Count()} préstamos)").ToListAsync();
            var usuariosSancionados = await _context.Multas.Include(x => x.Usuario).GroupBy(x => x.Usuario!.NombreCompleto).OrderByDescending(x => x.Count()).Take(5).Select(x => $"{x.Key} ({x.Count()} multas)").ToListAsync();

            return new DashboardAdminDto
            {
                TotalLibros = await _context.Libros.CountAsync(),
                TotalUsuarios = await _context.Usuarios.CountAsync(),
                PrestamosActivos = await _context.Prestamos.CountAsync(x => x.Estado == "Entregado"),
                MultasPendientes = await _context.Multas.CountAsync(x => x.Estado == "Pendiente"),
                MultasRecaudadas = await _context.Multas.Where(x => x.Estado == "Pagada").SumAsync(x => (decimal?)x.Monto) ?? 0,
                PrestamosVencidos = await _context.Prestamos.CountAsync(x => x.Estado == "Entregado" && x.FechaDevolucionMaxima < DateTime.Now),
                LibrosSinStock = await _context.Libros.CountAsync(x => x.Stock <= 0),
                MontoPendienteMultas = await _context.Multas.Where(x => x.Estado == "Pendiente").SumAsync(x => (decimal?)x.Monto) ?? 0,
                TopLibros = topLibros,
                UsuariosSancionados = usuariosSancionados
            };
        }

        public async Task<DashboardBibliotecarioDto> GetDashboardBibliotecarioAsync()
        {
            var hoy = DateTime.Today;
            var manana = hoy.AddDays(1);
            var topLibros = await _context.Prestamos.Include(x => x.Libro).GroupBy(x => x.Libro!.Titulo).OrderByDescending(x => x.Count()).Take(5).Select(x => $"{x.Key} ({x.Count()} préstamos)").ToListAsync();

            return new DashboardBibliotecarioDto
            {
                StockTotal = await _context.Libros.SumAsync(x => x.Stock),
                PrestamosHoy = await _context.Prestamos.CountAsync(x => x.FechaPrestamo >= hoy && x.FechaPrestamo < manana),
                DevolucionesPendientes = await _context.Prestamos.CountAsync(x => x.Estado == "Entregado"),
                MultasPendientes = await _context.Multas.CountAsync(x => x.Estado == "Pendiente"),
                PrestamosVencidos = await _context.Prestamos.CountAsync(x => x.Estado == "Entregado" && x.FechaDevolucionMaxima < DateTime.Now),
                LibrosSinStock = await _context.Libros.CountAsync(x => x.Stock <= 0),
                TopLibros = topLibros
            };
        }
        public async Task<DashboardLectorDto>
GetDashboardLectorAsync(
    int usuarioId)
        {
            var actuales =
                await _context.Prestamos
                    .Include(x => x.Libro)
                    .Where(x =>
                        x.UsuarioId == usuarioId &&
                        x.Estado == "Entregado")
                    .Select(x => new
                    {
                        x.LibroId,
                        Titulo = x.Libro!.Titulo,
                        x.FechaDevolucionMaxima,
                        UrlImagen = x.Libro!.UrlImagen
                    })
                    .ToListAsync();

            var leidos =
    await _context.Prestamos
        .Include(x => x.Libro)
        .Where(x =>
            x.UsuarioId == usuarioId &&
            x.Estado == "Devuelto")
        .Select(x => new
        {
            x.LibroId,

            Titulo = x.Libro!.Titulo,

            x.FechaEntregaReal,

            UrlImagen = x.Libro!.UrlImagen,

            TieneResena =
                _context.Resenas.Any(r =>
                    r.UsuarioId == usuarioId &&
                    r.LibroId == x.LibroId)
        })
        .ToListAsync();

            return new DashboardLectorDto
            {
                MisLibrosActuales =
                    actuales.Cast<object>()
                        .ToList(),

                BibliotecaLeidos =
                    leidos.Cast<object>()
                        .ToList()
            };
        }
        //PRUEBA
    }
}