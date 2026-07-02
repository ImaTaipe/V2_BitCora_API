using BitCoraAPI.DTOs.Categorias;
using BitCoraAPI.Services;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BitCoraAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _service;

    public CategoriasController(
        ICategoriaService service)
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
        var categoria =
            await _service.GetByIdAsync(id);

        if (categoria == null)
            return NotFound();

        return Ok(categoria);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<IActionResult>
        Create(
            CreateCategoriaDto dto)
    {
        return Ok(
            await _service.CreateAsync(dto));
    }

    [Authorize(Roles = "Administrador")]
    [HttpPut("{id}")]
    public async Task<IActionResult>
        Update(
            int id,
            UpdateCategoriaDto dto)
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
            return NotFound();

        return Ok();
    }
}