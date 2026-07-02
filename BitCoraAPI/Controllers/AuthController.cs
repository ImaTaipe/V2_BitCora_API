using BitCoraAPI.DTOs.Auth;
using BitCoraAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BitCoraAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(
        IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult>
        Login(LoginRequestDto dto)
    {
        var response =
            await _authService.LoginAsync(dto);

        if (response == null)
        {
            return Unauthorized(
                "Correo o contraseña incorrectos");
        }

        return Ok(response);
    }

    [HttpPost("register")]
    public async Task<IActionResult>
Register(RegisterDto dto)
    {
        var response =
            await _authService
                .RegisterAsync(dto);

        if (response == null)
        {
            return BadRequest(
                "El correo ya existe");
        }

        return Ok(response);
    }
}
