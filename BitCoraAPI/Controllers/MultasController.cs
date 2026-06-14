using BitCoraAPI.DTOs.Multas;
using BitCoraAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BitCoraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MultasController : ControllerBase
    {
        private readonly IMultaService _service;

        public MultasController(IMultaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(
                await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var multa =
                await _service.GetByIdAsync(id);

            if (multa == null)
                return NotFound();

            return Ok(multa);
        }

        [Authorize(Roles =
            "Administrador,Bibliotecario")]
        [HttpPost]
        public async Task<IActionResult>
            Create(CreateMultaDto dto)
        {
            return Ok(
                await _service.CreateAsync(dto));
        }

        [Authorize(Roles =
            "Administrador,Bibliotecario")]
        [HttpPut("pagar/{id}")]
        public async Task<IActionResult>
            Pagar(int id)
        {
            var result =
                await _service
                    .MarcarPagadaAsync(id);

            if (!result)
                return NotFound();

            return Ok();
        }

        [Authorize(Roles =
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
