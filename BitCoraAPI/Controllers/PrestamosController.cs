using BitCoraAPI.DTOs.Prestamos;
using BitCoraAPI.Services;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BitCoraAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PrestamosController : ControllerBase
{
    private readonly IPrestamoService _service;

    public PrestamosController(
        IPrestamoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult>
        GetAll()
    {
        return Ok(
            await _service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult>
        GetById(int id)
    {
        var prestamo =
            await _service.GetByIdAsync(id);

        if (prestamo == null)
            return NotFound();

        return Ok(prestamo);
    }

    [Authorize(
        Roles =
        "Administrador,Bibliotecario")]
    [HttpPost]
    public async Task<IActionResult>
        Create(
            CreatePrestamoDto dto)
    {
        return Ok(
            await _service.CreateAsync(dto));
    }

    [Authorize(
        Roles =
        "Administrador,Bibliotecario")]
    [HttpPut("devolver/{id}")]
    public async Task<IActionResult>
        Devolver(int id)
    {
        var result =
            await _service.DevolverAsync(id);

        if (!result)
            return BadRequest();

        return Ok();
    }

    [HttpGet("activos-usuario/{usuarioId}")]
    public async Task<IActionResult> GetActivosUsuario(int usuarioId)
    {
        var prestamos = await _service.GetAllAsync();

        var activos = prestamos
            .Where(x =>
                x.UsuarioId == usuarioId &&
                x.Estado != "Devuelto")
            .ToList();

        return Ok(activos);
    }

    [Authorize]
    [HttpGet("mis-libros-resenables")]
    public async Task<IActionResult>
    MisLibrosResenables()
    {
        var usuarioId =
            int.Parse(
                User.FindFirst(
                    System.Security.Claims.ClaimTypes
                        .NameIdentifier)!
                .Value);

        return Ok(
            await _service
                .GetLibrosResenablesAsync(
                    usuarioId));
    }
}