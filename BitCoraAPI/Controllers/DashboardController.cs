using BitCoraAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BitCoraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController
        : ControllerBase
    {
        private readonly IDashboardService _service;

        public DashboardController(
            IDashboardService service)
        {
            _service = service;
        }

        [Authorize(Roles = "Administrador")]
        [HttpGet("admin")]
        public async Task<IActionResult>
            Admin()
        {
            return Ok(
                await _service
                    .GetDashboardAdminAsync());
        }

        [Authorize(
            Roles =
            "Administrador,Bibliotecario")]
        [HttpGet("bibliotecario")]
        public async Task<IActionResult>
            Bibliotecario()
        {
            return Ok(
                await _service
                    .GetDashboardBibliotecarioAsync());
        }
    }
}