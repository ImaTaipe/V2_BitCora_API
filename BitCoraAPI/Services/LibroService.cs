using AutoMapper;

using BitCoraAPI.Data;
using BitCoraAPI.DTOs.Libros;
using BitCoraAPI.Models;

using Microsoft.EntityFrameworkCore;

namespace BitCoraAPI.Services;

public class LibroService : ILibroService
{
    private readonly BibliotecaDbContext _context;

    private readonly IMapper _mapper;

    private readonly IWebHostEnvironment _environment;

    private readonly IHttpContextAccessor _httpContextAccessor;

    public LibroService(
        BibliotecaDbContext context,
        IMapper mapper,
        IWebHostEnvironment environment,
        IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _mapper = mapper;
        _environment = environment;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<List<LibroDto>> GetAllAsync()
    {
        var libros =
    await _context.Libros
    .Include(x => x.Resenas)
    .Include(x => x.Categoria)
        .Where(x => x.Estado)
        .OrderBy(x => x.Titulo)
        .ToListAsync();

        return _mapper.Map<List<LibroDto>>(libros);
    }

    public async Task<LibroDto?> GetByIdAsync(int id)
    {
        var libro =
            await _context.Libros
                .Include(x => x.Resenas)
                .Include(x => x.Categoria)
                .FirstOrDefaultAsync(x => x.Id == id);

        if (libro == null)
            return null;

        return _mapper.Map<LibroDto>(libro);
    }

    public async Task<LibroDto> CreateAsync(
        CreateLibroDto dto)
    {
        string? imageUrl = null;

        if (dto.Imagen != null)
        {
            imageUrl =
                await SaveImage(dto.Imagen);
        }

        var libro = new Libro
        {
            Titulo = dto.Titulo,
            Autor = dto.Autor,
            Editorial = dto.Editorial,
            Sinopsis = dto.Sinopsis,
            ISBN = dto.ISBN,
            Anio = dto.Anio,
            Stock = dto.Stock,
            Estado = dto.Estado,
            UrlImagen = imageUrl,
            FechaCreacion = DateTime.Now,
            CategoriaId = dto.CategoriaId,
        };

        _context.Libros.Add(libro);

        await _context.SaveChangesAsync();

        return _mapper.Map<LibroDto>(libro);
    }

    public async Task<bool> UpdateAsync(
    int id,
    UpdateLibroDto dto)
    {
        var libro =
            await _context.Libros
                .FirstOrDefaultAsync(x => x.Id == id);

        if (libro == null)
            return false;

        libro.Titulo = dto.Titulo;
        libro.Autor = dto.Autor;
        libro.Editorial = dto.Editorial;
        libro.Sinopsis = dto.Sinopsis;
        libro.ISBN = dto.ISBN;
        libro.Anio = dto.Anio;
        libro.Stock = dto.Stock;
        libro.Estado = dto.Estado;
        libro.CategoriaId =
    string.IsNullOrWhiteSpace(dto.CategoriaId)
        ? null
        : int.Parse(dto.CategoriaId);

        if (dto.Imagen != null)
        {
            libro.UrlImagen = await SaveImage(dto.Imagen);
        }
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var libro =
            await _context.Libros
                .FirstOrDefaultAsync(x => x.Id == id);

        if (libro == null) return false;

        var tienePrestamos =
            await _context.Prestamos
                .AnyAsync(x => x.LibroId == id);

        if (tienePrestamos)
            return false;

        libro.Estado = false;

        await _context.SaveChangesAsync();

        return true;
    }

    private async Task<string> SaveImage(
        IFormFile file)
    {
        var fileName =
            $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

        var folderPath =
            Path.Combine(
                _environment.WebRootPath,
                "images");

        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        var filePath =
            Path.Combine(folderPath, fileName);

        using var stream =
            new FileStream(
                filePath,
                FileMode.Create);

        await file.CopyToAsync(stream);

        var request =
            _httpContextAccessor.HttpContext!.Request;
            
        return
            $"{request.Scheme}://{request.Host}/images/{fileName}";
    }
}