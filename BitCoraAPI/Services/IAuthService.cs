using BitCoraAPI.DTOs;
using BitCoraAPI.DTOs.Auth;

namespace BitCoraAPI.Services;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(
        LoginRequestDto dto);

    Task<LoginResponseDto?> RegisterAsync(
        RegisterDto dto);
}