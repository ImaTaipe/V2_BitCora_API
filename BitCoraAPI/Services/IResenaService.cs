using BitCoraAPI.DTOs.Resenas;

namespace BitCoraAPI.Services
{
    public interface IResenaService
    {
        Task<List<ResenaDto>> GetAllAsync();

        Task<ResenaDto?> GetByIdAsync(int id);

        Task<List<ResenaDto>> GetByLibroAsync(int libroId);
        Task<ResenaDto> CreateAsync(CreateResenaDto dto);

        Task<bool> DeleteAsync(int id);
    }
}