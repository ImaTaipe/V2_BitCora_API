using BitCoraAPI.DTOs.Categorias;

namespace BitCoraAPI.Services;

public interface ICategoriaService
{
    Task<List<CategoriaDto>> GetAllAsync();

    Task<CategoriaDto?> GetByIdAsync(int id);

    Task<CategoriaDto> CreateAsync(
        CreateCategoriaDto dto);

    Task<bool> UpdateAsync(
        int id,
        UpdateCategoriaDto dto);

    Task<bool> DeleteAsync(int id);
}