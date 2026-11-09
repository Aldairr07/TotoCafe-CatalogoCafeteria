using CatalogoCafeteria.Api.Contracts.Services;
using CatalogoCafeteria.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoCafeteria.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ObtenerCategoriasPublicas()
        {
            var categorias =
                await _categoriaService.GetCategoriasPublicasAsync();

            var resultado = categorias.Select(c => new CategoriaDto
            {
                IdCategoria = c.Id,
                Nombre = c.Nombre,
                Descripcion = c.Descripcion,
                Activo = c.Activo,
                Orden = c.Orden
            });

            return Ok(resultado);
        }
    }
}