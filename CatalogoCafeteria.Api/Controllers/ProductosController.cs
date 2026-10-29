using CatalogoCafeteria.Api.Contracts.Services;
using CatalogoCafeteria.Shared.Constants;
using CatalogoCafeteria.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoCafeteria.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoService _productoService;
        public ProductosController(IProductoService productoService)
        {
            this._productoService = productoService;
        }

        [HttpPost]
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> CrearProducto([FromBody] ProductoDto productoDto)
        {
            try
            {
                var producto = await _productoService.CreateProductoAsync(productoDto);

                return StatusCode(201, new
                {
                    mensaje = "Producto registrado correctamente.",
                    producto = new
                    {
                        producto.Id,
                        producto.Nombre,
                        producto.Descripcion,
                        producto.Precio,
                        producto.ImagenUrl,
                        producto.CategoriaId,
                        producto.Activo
                    }
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
        }
    }
}
