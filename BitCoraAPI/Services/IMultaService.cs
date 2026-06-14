using BitCoraAPI.DTOs.Multas;

namespace BitCoraAPI.Services
{
    public interface IMultaService
    {
        Task<List<MultaDto>> GetAllAsync();

        Task<MultaDto?> GetByIdAsync(int id);

        Task<MultaDto> CreateAsync(CreateMultaDto dto);

        Task<bool> MarcarPagadaAsync(int id);

        Task<bool> DeleteAsync(int id);
    }
}