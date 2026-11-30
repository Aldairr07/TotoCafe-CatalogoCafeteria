
using CatalogoCafeteria.Api.Contracts.Services;
using CatalogoCafeteria.Shared.Constants;
using CatalogoCafeteria.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CatalogoCafeteria.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoService _productoService;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<ProductosController> _logger;

        public ProductosController(
            IProductoService productoService,
            IWebHostEnvironment environment,
            ILogger<ProductosController> logger)
        {
            _productoService = productoService;
            _environment = environment;
            _logger = logger;
        }

        // 1. CATÁLOGO PÚBLICO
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

        // 2. CONSULTA ADMINISTRATIVA
        [HttpGet("admin")]
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> ObtenerProductosAdmin()
        {
            var productos =
                await _productoService.GetProductosAdminAsync();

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

        // 3. CONSULTAR PRODUCTO POR ID
        [HttpGet("{id:int}")]
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> ObtenerProductoPorId(int id)
        {
            try
            {
                var producto =
                    await _productoService.GetProductoByIdAsync(id);

                if (producto == null)
                {
                    return NotFound(new
                    {
                        mensaje = $"No se encontró el producto con ID {id}."
                    });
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

        // 4. DETALLE PÚBLICO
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
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // 5. CREAR PRODUCTO
        [HttpPost]
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> CrearProducto(
            [FromBody] ProductoDto productoDto)
        {
            try
            {
                var producto =
                    await _productoService.CreateProductoAsync(productoDto);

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

        // 6. ACTUALIZAR PRODUCTO
        [HttpPut("{id:int}")]
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> ActualizarProducto(
            int id,
            [FromBody] ProductoDto productoDto)
        {
            try
            {
                var producto =
                    await _productoService.UpdateProductoAsync(id, productoDto);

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

        // 7. DESACTIVAR PRODUCTO
        [HttpPatch("{id:int}/desactivar")]
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> DesactivarProducto(int id)
        {
            try
            {
                var producto =
                    await _productoService.DesactivarProductoAsync(id);

                return Ok(new
                {
                    mensaje = "Producto desactivado correctamente.",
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

        // 8. SUBIR O ACTUALIZAR IMAGEN
        [HttpPost("{id:int}/imagen")]
        [Authorize(Roles = Roles.Administrador)]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> SubirImagen(
            int id,
            IFormFile archivo)
        {
            if (archivo == null || archivo.Length == 0)
            {
                _logger.LogWarning(
                    "Imagen rechazada para producto {ProductoId}: archivo nulo o vacío.",
                    id);

                return BadRequest(new
                {
                    mensaje = "Debes seleccionar una imagen."
                });
            }

            const long maximoBytes = 5 * 1024 * 1024;

            if (archivo.Length > maximoBytes)
            {
                _logger.LogWarning(
                    "Imagen rechazada para producto {ProductoId}: tamaño {TamanoBytes} bytes supera el máximo de {MaximoBytes} bytes.",
                    id,
                    archivo.Length,
                    maximoBytes);

                return BadRequest(new
                {
                    mensaje = "La imagen no puede superar los 5 MB."
                });
            }

            var producto =
                await _productoService.GetProductoByIdAsync(id);

            if (producto == null)
            {
                _logger.LogWarning(
                    "Imagen rechazada: no existe el producto con ID {ProductoId}.",
                    id);

                return NotFound(new
                {
                    mensaje = $"No existe el producto con ID {id}."
                });
            }

            var extension =
                Path.GetExtension(archivo.FileName).ToLowerInvariant();

            var formatosPermitidos = new Dictionary<string, string>
            {
                { ".jpg", "image/jpeg" },
                { ".jpeg", "image/jpeg" },
                { ".png", "image/png" },
                { ".webp", "image/webp" }
            };

            if (!formatosPermitidos.TryGetValue(
                    extension, out var mimeEsperado) ||
                !string.Equals(
                    archivo.ContentType,
                    mimeEsperado,
                    StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning(
                    "Imagen rechazada para producto {ProductoId}: formato no permitido (extensión '{Extension}', ContentType '{ContentType}').",
                    id,
                    extension,
                    archivo.ContentType);

                return BadRequest(new
                {
                    mensaje = "Formato no permitido. Utiliza JPG, PNG o WebP."
                });
            }

            byte[] encabezado = new byte[12];

            await using (var stream = archivo.OpenReadStream())
            {
                int bytesLeidos =
                    await stream.ReadAsync(encabezado.AsMemory());

                bool imagenValida = extension switch
                {
                    ".jpg" or ".jpeg" =>
                        bytesLeidos >= 3 &&
                        encabezado[0] == 0xFF &&
                        encabezado[1] == 0xD8 &&
                        encabezado[2] == 0xFF,

                    ".png" =>
                        bytesLeidos >= 8 &&
                        encabezado[0] == 0x89 &&
                        encabezado[1] == 0x50 &&
                        encabezado[2] == 0x4E &&
                        encabezado[3] == 0x47 &&
                        encabezado[4] == 0x0D &&
                        encabezado[5] == 0x0A &&
                        encabezado[6] == 0x1A &&
                        encabezado[7] == 0x0A,

                    ".webp" =>
                        bytesLeidos >= 12 &&
                        encabezado[0] == (byte)'R' &&
                        encabezado[1] == (byte)'I' &&
                        encabezado[2] == (byte)'F' &&
                        encabezado[3] == (byte)'F' &&
                        encabezado[8] == (byte)'W' &&
                        encabezado[9] == (byte)'E' &&
                        encabezado[10] == (byte)'B' &&
                        encabezado[11] == (byte)'P',

                    _ => false
                };

                if (!imagenValida)
                {
                    _logger.LogWarning(
                        "Imagen rechazada para producto {ProductoId}: el contenido binario no corresponde a la extensión '{Extension}'.",
                        id,
                        extension);

                    return BadRequest(new
                    {
                        mensaje = "El contenido no corresponde a una imagen válida."
                    });
                }
            }

            string raizWeb = _environment.WebRootPath
                ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

            string carpeta = Path.Combine(
                raizWeb,
                "imagenes",
                "productos");

            Directory.CreateDirectory(carpeta);

            string nombreArchivo =
                $"{Guid.NewGuid():N}{extension}";

            string rutaFisica =
                Path.Combine(carpeta, nombreArchivo);

            string imagenUrl =
                $"/imagenes/productos/{nombreArchivo}";

            try
            {
                await using (var destino = new FileStream(
                    rutaFisica,
                    FileMode.CreateNew,
                    FileAccess.Write))
                {
                    await archivo.CopyToAsync(destino);
                }

                var productoDto = new ProductoDto
                {
                    IdProducto = producto.Id,
                    IdCategoria = producto.CategoriaId,
                    Nombre = producto.Nombre,
                    Descripcion = producto.Descripcion,
                    Precio = producto.Precio,
                    ImagenUrl = imagenUrl,
                    Activo = producto.Activo
                };

                var actualizado =
                    await _productoService.UpdateProductoAsync(
                        id,
                        productoDto);

                _logger.LogInformation(
                    "Imagen actualizada correctamente para producto {ProductoId}: {ImagenUrl}",
                    actualizado.Id,
                    actualizado.ImagenUrl);

                return Ok(new
                {
                    mensaje = "Imagen del producto actualizada correctamente.",
                    idProducto = actualizado.Id,
                    nombre = actualizado.Nombre,
                    imagenUrl = actualizado.ImagenUrl
                });
            }
            catch (KeyNotFoundException)
            {
                if (System.IO.File.Exists(rutaFisica))
                    System.IO.File.Delete(rutaFisica);

                _logger.LogWarning(
                    "Imagen descartada: no se encontró el producto {ProductoId} al actualizar.",
                    id);

                return NotFound(new
                {
                    mensaje = "No se encontró el producto."
                });
            }
            catch (ArgumentException ex)
            {
                if (System.IO.File.Exists(rutaFisica))
                    System.IO.File.Delete(rutaFisica);

                _logger.LogWarning(
                    "Imagen rechazada para producto {ProductoId} por validación: {Mensaje}",
                    id,
                    ex.Message);

                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
            catch (Exception ex)
            {
                if (System.IO.File.Exists(rutaFisica))
                    System.IO.File.Delete(rutaFisica);

                _logger.LogError(
                    ex,
                    "Error inesperado al guardar la imagen del producto {ProductoId}.",
                    id);

                throw;
            }
        }
    }
}
