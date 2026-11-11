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

        // 1. CATÁLOGO PÚBLICO: Solo devuelve productos con Activo == true
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ObtenerCatalogoPublico()
        {
            var productos =
                await _productoService.GetProductosPublicosAsync();

            var resultado = productos.Select(p => new ProductoDto
            {
                IdProducto = p.Id,
                IdCategoria = p.CategoriaId,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                ImagenUrl = p.ImagenUrl,
                Activo = p.Activo,
               

                Categoria = p.Categoria == null
                    ? null
                    : new CategoriaDto
                    {
                        IdCategoria = p.Categoria.Id,
                        Nombre = p.Categoria.Nombre,
                        Descripcion = p.Categoria.Descripcion,
                        Activo = p.Categoria.Activo,
                        Orden = p.Categoria.Orden
                    }
            });

            return Ok(resultado);
        }

        // 2. CONSULTA ADMINISTRATIVA: Incluye productos activos e inactivos
        [HttpGet("admin")]
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> ObtenerProductosAdmin()
        {
            var productos = await _productoService.GetProductosAdminAsync();

            var resultado = productos.Select(p => new
            {
                p.Id,
                p.Nombre,
                p.Descripcion,
                p.Precio,
                p.ImagenUrl,
                p.CategoriaId,
                CategoriaNombre = p.Categoria?.Nombre,
                CategoriaActivo = p.Categoria == null || p.Categoria.Activo,
                p.Activo
            });

            return Ok(resultado);
        }

        // 3. CONSULTA POR ID (Administración): Para cargar datos al editar
        [HttpGet("{id:int}")]
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> ObtenerProductoPorId(int id)
        {
            try
            {
                var producto = await _productoService.GetProductoByIdAsync(id);

                if (producto == null)
                {
                    return NotFound(new { mensaje = $"No se encontró el producto con ID {id}." });
                }

                return Ok(new
                {
                    producto.Id,
                    producto.Nombre,
                    producto.Descripcion,
                    producto.Precio,
                    producto.ImagenUrl,
                    producto.CategoriaId,
                    CategoriaNombre = producto.Categoria?.Nombre,
                    producto.Activo
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // 4. DETALLE PÚBLICO: Solo productos activos con categoría activa
        [HttpGet("publico/{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> ObtenerProductoPublicoPorId(int id)
        {
            try
            {
                var producto =
                    await _productoService.GetProductoPublicoByIdAsync(id);

                if (producto == null)
                {
                    return NotFound(new
                    {
                        mensaje = $"No se encontró el producto con ID {id}."
                    });
                }

                var resultado = new ProductoDto
                {
                    IdProducto = producto.Id,
                    IdCategoria = producto.CategoriaId,
                    Nombre = producto.Nombre,
                    Descripcion = producto.Descripcion,
                    Precio = producto.Precio,
                    ImagenUrl = producto.ImagenUrl,
                    Activo = producto.Activo,
                  

                    Categoria = producto.Categoria == null
                        ? null
                        : new CategoriaDto
                        {
                            IdCategoria = producto.Categoria.Id,
                            Nombre = producto.Categoria.Nombre,
                            Descripcion = producto.Categoria.Descripcion,
                            Activo = producto.Categoria.Activo,
                            Orden = producto.Categoria.Orden
                        }
                };

                return Ok(resultado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
        }

        // 5. CREAR PRODUCTO (Existente)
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
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // 6. ACTUALIZAR PRODUCTO: Modifica nombre, descripción, precio, categoría, imagen y estado
        [HttpPut("{id:int}")]
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> ActualizarProducto(int id, [FromBody] ProductoDto productoDto)
        {
            try
            {
                var producto = await _productoService.UpdateProductoAsync(id, productoDto);

                return Ok(new
                {
                    mensaje = "Producto actualizado correctamente.",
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
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // 7. BAJA LÓGICA: Desactiva el producto mediante Activo = false sin borrarlo de la BD
        [HttpPatch("{id:int}/desactivar")]
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> DesactivarProducto(int id)
        {
            try
            {
                var producto = await _productoService.DesactivarProductoAsync(id);

                return Ok(new
                {
                    mensaje = "Producto desactivado correctamente (baja lógica aplicada).",
                    producto = new
                    {
                        producto.Id,
                        producto.Nombre,
                        producto.Activo
                    }
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}