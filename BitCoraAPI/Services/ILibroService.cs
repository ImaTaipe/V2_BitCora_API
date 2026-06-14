using BitCoraAPI.DTOs.Libros;

namespace BitCoraAPI.Services;

public interface ILibroService
{
    Task<List<LibroDto>> GetAllAsync();

    Task<LibroDto?> GetByIdAsync(int id);

    Task<LibroDto> CreateAsync(
        CreateLibroDto dto);

    Task<bool> UpdateAsync(
        int id,
        UpdateLibroDto dto);

    Task<bool> DeleteAsync(int id);
}