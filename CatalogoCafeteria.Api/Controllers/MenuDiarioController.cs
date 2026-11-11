using CatalogoCafeteria.Api.Contracts.Services;
using CatalogoCafeteria.Api.Models;
using CatalogoCafeteria.Shared.Constants;
using CatalogoCafeteria.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CatalogoCafeteria.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MenuDiarioController : ControllerBase
    {
        private readonly IMenuDiarioService _menuDiarioService;

        public MenuDiarioController(IMenuDiarioService menuDiarioService)
        {
            this._menuDiarioService = menuDiarioService;
        }
        //Consultar Menu por fecha
        [HttpGet("{fecha}")]
        [AllowAnonymous]
        public async Task<IActionResult> ObtenerMenuPublico(DateOnly fecha)
        {
            var menu = await _menuDiarioService.GetMenuPublicoByFechaAsync(fecha);

            if (menu == null)
            {
                return NotFound(new
                {
                    mensaje = $"No hay un menú disponible para el {fecha:yyyy-MM-dd}."
                });
            }

            return Ok(MapearMenu(menu, incluirAuditoria: false));
        }

        // Consultar Menú completo por fecha (Administración)
        [HttpGet("admin/{fecha}")]
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> ObtenerMenuAdmin(DateOnly fecha)
        {
            var menu = await _menuDiarioService.GetMenuAdminByFechaAsync(fecha);

            if (menu == null)
            {
                return NotFound(new
                {
                    mensaje = $"No existe un menú registrado para el {fecha:yyyy-MM-dd}."
                });
            }

            return Ok(MapearMenu(menu, incluirAuditoria: true));
        }

        //Crear Menu
        [HttpPost]
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> CrearMenu([FromBody] CrearMenuDiarioDto menuDto)
        {
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(usuarioId))
            {
                return Unauthorized(new { mensaje = "No se pudo identificar al usuario." });
            }

            try
            {
                var menu = await _menuDiarioService.CreateMenuAsync(menuDto, usuarioId);

                return StatusCode(201, new
                {
                    mensaje = "Menú del día registrado correctamente.",
                    menu = MapearMenu(menu, incluirAuditoria: true)
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        //Actualizar Menu
        [HttpPut("{fecha}")]
        [Authorize(Roles = Roles.Administrador)]
        public async Task<IActionResult> ActualizarMenu(DateOnly fecha, [FromBody] ActualizarMenuDiarioDto menuDto)
        {
            try
            {
                var menu = await _menuDiarioService.UpdateMenuAsync(fecha, menuDto);

                return Ok(new
                {
                    mensaje = "Menú del día actualizado correctamente.",
                    menu = MapearMenu(menu, incluirAuditoria: true)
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

        // En la consulta pública no se expone quién creó el menú
        private static MenuDiarioDto MapearMenu(MenuDiario menu, bool incluirAuditoria)
        {
            return new MenuDiarioDto
            {
                IdMenu = menu.Id,
                Fecha = menu.Fecha,
                Activo = menu.Activo,
                CreadoPorId = incluirAuditoria ? menu.CreadoPorId : string.Empty,
                CreadoPorNombre = incluirAuditoria
                    ? menu.CreadoPor?.NombreCompleto ?? menu.CreadoPor?.Email
                    : null,
                Detalles = menu.Detalles
                    .OrderBy(d => d.Producto?.Categoria?.Orden)
                    .ThenBy(d => d.Producto?.Nombre)
                    .Select(MapearDetalle)
                    .ToList()
            };
        }

        private static MenuDiarioDetalleDto MapearDetalle(MenuDiarioDetalle detalle)
        {
            var producto = detalle.Producto;

            return new MenuDiarioDetalleDto
            {
                IdDetalle = detalle.Id,
                IdMenu = detalle.MenuDiarioId,
                IdProducto = detalle.ProductoId,
                Disponible = detalle.Disponible,
                PrecioEspecial = detalle.PrecioDia,
                Producto = producto == null
                    ? null
                    : new ProductoDto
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
                    }
            };
        }

    }
}
