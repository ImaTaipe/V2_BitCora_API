using BitCoraAPI.DTOs.Prestamos;

namespace BitCoraAPI.Services;

public interface IPrestamoService
{
    Task<List<PrestamoDto>> GetAllAsync();

    Task<PrestamoDto?> GetByIdAsync(int id);

    Task<PrestamoDto> CreateAsync(
        CreatePrestamoDto dto);

    Task<bool> DevolverAsync(int id);
    Task<List<LibroResenableDto>>
    GetLibrosResenablesAsync(
        int usuarioId);
}