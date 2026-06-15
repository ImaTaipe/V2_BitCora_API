using BitCoraAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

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

        [Authorize(Roles = "Lector")]
        [HttpGet("lector")]
        public async Task<IActionResult>
Lector()
        {
            var usuarioId =
                int.Parse(
                    User.FindFirst(
                        ClaimTypes.NameIdentifier)!
                    .Value);

            return Ok(
                await _service
                    .GetDashboardLectorAsync(
                        usuarioId));
        }
    }
}