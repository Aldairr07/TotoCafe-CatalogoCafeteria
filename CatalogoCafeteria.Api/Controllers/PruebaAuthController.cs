using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoCafeteria.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PruebaAuthController : ControllerBase
    {
        [Authorize]
        [HttpGet]
        public IActionResult Probar()
        {
            return Ok("Token JWT válido");
        }

        [Authorize(Roles = "Administrador")]
        [HttpGet("admin")]
        public IActionResult ProbarAdministrador()
        {
            return Ok("Acceso permitido para Administrador");
        }
    }
}