using BitCoraAPI.DTOs.Libros;
using BitCoraAPI.Services;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BitCoraAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LibrosController : ControllerBase
{
    private readonly ILibroService _service;

    public LibrosController(
        ILibroService service)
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
        var libro =
            await _service.GetByIdAsync(id);

        if (libro == null)
            return NotFound();

        return Ok(libro);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult>
        Create(
            [FromForm]
            CreateLibroDto dto)
    {
        var libro =
            await _service.CreateAsync(dto);

        return Ok(libro);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPut("{id}")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult>
    Update(
        int id,
        [FromForm] UpdateLibroDto dto)
    {
        var result =
            await _service.UpdateAsync(
                id,
                dto);

        if (!result)
            return NotFound();

        return Ok();
    }

    [Authorize(Roles = "Administrador")]
    [HttpDelete("{id}")]
    public async Task<IActionResult>
        Delete(int id)
    {
        var result =
    await _service.DeleteAsync(id);

        if (!result)
        {
            return BadRequest(
                "No se puede eliminar un libro con préstamos registrados");
        }

        return Ok();
    }
}