using BitCoraAPI.DTOs.Usuarios;

namespace BitCoraAPI.Services;

public interface IUsuarioService
{
    Task<List<UsuarioDto>> GetAllAsync();

    Task<UsuarioDto?> GetByIdAsync(int id);

    Task<UsuarioDto> CreateAsync(
        CreateUsuarioDto dto);

    Task<bool> UpdateAsync(
        int id,
        UpdateUsuarioDto dto);

    Task<bool> DeleteAsync(int id);
}