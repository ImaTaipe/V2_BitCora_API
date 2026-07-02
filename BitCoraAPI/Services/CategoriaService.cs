using AutoMapper;

using BitCoraAPI.Data;
using BitCoraAPI.DTOs.Categorias;
using BitCoraAPI.Models;

using Microsoft.EntityFrameworkCore;

namespace BitCoraAPI.Services;

public class CategoriaService : ICategoriaService
{
    private readonly BibliotecaDbContext _context;

    private readonly IMapper _mapper;

    public CategoriaService(
        BibliotecaDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<CategoriaDto>>
        GetAllAsync()
    {
        var categorias =
            await _context.Categorias
                .Where(x => x.Estado)
                .OrderBy(x => x.Nombre)
                .ToListAsync();

        return _mapper.Map<List<CategoriaDto>>(
            categorias);
    }

    public async Task<CategoriaDto?>
        GetByIdAsync(int id)
    {
        var categoria =
            await _context.Categorias
                .FirstOrDefaultAsync(x =>
                    x.Id == id);

        if (categoria == null)
            return null;

        return _mapper.Map<CategoriaDto>(
            categoria);
    }

    public async Task<CategoriaDto>
        CreateAsync(
            CreateCategoriaDto dto)
    {
        var existe =
            await _context.Categorias
                .AnyAsync(x =>
                    x.Nombre == dto.Nombre);

        if (existe)
            throw new Exception(
                "La categoría ya existe");

        var categoria =
            new Categoria
            {
                Nombre = dto.Nombre,
                Estado = true
            };

        _context.Categorias.Add(
            categoria);

        await _context.SaveChangesAsync();

        return _mapper.Map<CategoriaDto>(
            categoria);
    }

    public async Task<bool>
        UpdateAsync(
            int id,
            UpdateCategoriaDto dto)
    {
        var categoria =
            await _context.Categorias
                .FirstOrDefaultAsync(x =>
                    x.Id == id);

        if (categoria == null)
            return false;

        categoria.Nombre =
            dto.Nombre;

        categoria.Estado =
            dto.Estado;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool>
        DeleteAsync(int id)
    {
        var categoria =
            await _context.Categorias
                .FirstOrDefaultAsync(x =>
                    x.Id == id);

        if (categoria == null)
            return false;

        var tieneLibros =
            await _context.Libros
                .AnyAsync(x =>
                    x.CategoriaId == id);

        if (tieneLibros)
            throw new Exception(
                "No se puede eliminar una categoría con libros asociados");

        categoria.Estado = false;

        await _context.SaveChangesAsync();

        return true;
    }
}