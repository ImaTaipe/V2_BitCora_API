using BitCoraAPI.DTOs.Resenas;
using BitCoraAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BitCoraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResenasController : ControllerBase
    {
        private readonly IResenaService _service;

        public ResenasController(
            IResenaService service)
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
            var resena =
                await _service.GetByIdAsync(id);

            if (resena == null)
                return NotFound();

            return Ok(resena);
        }

        [HttpGet("libro/{libroId}")]
        public async Task<IActionResult>
            GetByLibro(int libroId)
        {
            return Ok(
                await _service
                    .GetByLibroAsync(libroId));
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(CreateResenaDto dto)
        {
            var usuarioId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value
            );

            return Ok(await _service.CreateAsync(dto, usuarioId));
        }

        [Authorize(
            Roles =
            "Administrador")]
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
}