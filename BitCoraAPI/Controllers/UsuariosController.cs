using BitCoraAPI.DTOs.Usuarios;
using BitCoraAPI.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BitCoraAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _service;

    public UsuariosController(IUsuarioService service)
    {
        _service = service;
    }

    // --- MÉTODOS PROTEGIDOS POR ROLES ---

    [HttpGet]
    [Authorize(Roles = "Administrador, Bibliotecario")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Administrador, Bibliotecario")]
    public async Task<IActionResult> GetById(int id)
    {
        var usuario = await _service.GetByIdAsync(id);

        if (usuario == null)
            return NotFound();

        return Ok(usuario);
    }

    [HttpPost]
    [Authorize(Roles = "Administrador, Bibliotecario")]
    public async Task<IActionResult> Create(CreateUsuarioDto dto)
    {
        return Ok(await _service.CreateAsync(dto));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Administrador, Bibliotecario")]
    public async Task<IActionResult> Update(int id, UpdateUsuarioDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);

        if (!result)
            return NotFound();

        return Ok();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Administrador, Bibliotecario")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        if (!result)
            return NotFound();

        return Ok();
    }


    // --- MÉTODOS DE PERFIL (ACCESO PARA CUALQUIER USUARIO AUTENTICADO) ---

    [HttpGet("perfil")]
    [Authorize]
    public async Task<IActionResult> GetPerfil()
    {
        var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var perfil = await _service.GetPerfilAsync(usuarioId);

        if (perfil == null)
            return NotFound();

        return Ok(perfil);
    }

    [HttpPut("perfil")]
    [Authorize]
    public async Task<IActionResult> ActualizarPerfil(ActualizarPerfilDto dto)
    {
        var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await _service.ActualizarPerfilAsync(usuarioId, dto);

        if (!result)
            return NotFound();

        return Ok();
    }

    [HttpPut("cambiar-password")]
    [Authorize]
    public async Task<IActionResult> CambiarPassword(CambiarPasswordDto dto)
    {
        var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await _service.CambiarPasswordAsync(usuarioId, dto);

        if (!result)
        {
            return BadRequest("La contraseña actual es incorrecta");
        }

        return Ok();
    }
}