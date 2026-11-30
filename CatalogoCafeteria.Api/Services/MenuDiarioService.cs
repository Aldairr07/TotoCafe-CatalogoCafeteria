using CatalogoCafeteria.Api.Contracts.Repositories;
using CatalogoCafeteria.Api.Contracts.Services;
using CatalogoCafeteria.Api.Models;
using CatalogoCafeteria.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CatalogoCafeteria.Api.Services
{
    public class MenuDiarioService : IMenuDiarioService
    {
        private readonly IMenuDiarioRepository _menuDiarioRepository;
        private readonly ILogger<MenuDiarioService> _logger;

        public MenuDiarioService(
            IMenuDiarioRepository menuDiarioRepository,
            ILogger<MenuDiarioService> logger)
        {
            this._menuDiarioRepository = menuDiarioRepository;
            this._logger = logger;
        }

        public async Task<MenuDiario?> GetMenuPublicoByFechaAsync(DateOnly fecha)
        {
            return await _menuDiarioRepository.GetMenuPublicoByFechaAsync(fecha);
        }

        public async Task<MenuDiario?> GetMenuAdminByFechaAsync(DateOnly fecha)
        {
            return await _menuDiarioRepository.GetMenuCompletoByFechaAsync(fecha);
        }

        public async Task<MenuDiario> CreateMenuAsync(CrearMenuDiarioDto menuDto, string usuarioId)
        {
            var fecha = menuDto.Fecha!.Value;

            if (await _menuDiarioRepository.ExistsMenuByFechaAsync(fecha))
            {
                throw new ArgumentException($"Ya existe un menú para el {fecha:yyyy-MM-dd}.");
            }

            var productos = await ValidarProductosAsync(menuDto.Productos);

            var menu = new MenuDiario
            {
                Fecha = fecha,
                Activo = menuDto.Activo,
                CreadoPorId = usuarioId,
                Detalles = menuDto.Productos.Select(p => new MenuDiarioDetalle
                {
                    ProductoId = p.IdProducto,
                    PrecioDia = p.PrecioDia ?? productos[p.IdProducto].Precio,
                    Disponible = p.Disponible
                }).ToList()
            };

            try
            {
                await _menuDiarioRepository.CreateMenuAsync(menu);
                _logger.LogInformation(
                    "Menú diario creado correctamente para {Fecha} con {CantidadProductos} productos.",
                    fecha,
                    menu.Detalles.Count);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "Error de base de datos al crear el menú diario para {Fecha}.",
                    fecha);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error inesperado al crear el menú diario para {Fecha}.",
                    fecha);
                throw;
            }

            return (await _menuDiarioRepository.GetMenuCompletoByFechaAsync(fecha))!;
        }

        public async Task<MenuDiario> UpdateMenuAsync(DateOnly fecha, ActualizarMenuDiarioDto menuDto)
        {
            var menu = await _menuDiarioRepository.GetMenuParaEditarAsync(fecha)
                ?? throw new KeyNotFoundException($"No existe un menú para el {fecha:yyyy-MM-dd}.");

            var productos = await ValidarProductosAsync(menuDto.Productos);
            var ids = menuDto.Productos.Select(p => p.IdProducto).ToList();

            // Quitar los productos que ya no vienen
            var eliminados = menu.Detalles.Where(d => !ids.Contains(d.ProductoId)).ToList();

            // Actualizar los que siguen y agregar los nuevos
            foreach (var item in menuDto.Productos)
            {
                var detalle = menu.Detalles.FirstOrDefault(d => d.ProductoId == item.IdProducto);

                if (detalle == null)
                {
                    detalle = new MenuDiarioDetalle { ProductoId = item.IdProducto };
                    menu.Detalles.Add(detalle);
                }

                detalle.PrecioDia = item.PrecioDia ?? productos[item.IdProducto].Precio;
                detalle.Disponible = item.Disponible;
            }

            menu.Activo = menuDto.Activo;

            try
            {
                await _menuDiarioRepository.UpdateMenuAsync(menu, eliminados);
                _logger.LogInformation(
                    "Menú diario actualizado correctamente para {Fecha} ({CantidadProductos} productos).",
                    fecha,
                    menu.Detalles.Count);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "Error de base de datos al actualizar el menú diario para {Fecha}.",
                    fecha);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error inesperado al actualizar el menú diario para {Fecha}.",
                    fecha);
                throw;
            }

            return (await _menuDiarioRepository.GetMenuCompletoByFechaAsync(fecha))!;
        }

        // Revisar repetidos, que existan y que estén activos
        private async Task<Dictionary<int, Producto>> ValidarProductosAsync(List<MenuDiarioProductoDto> items)
        {
            var ids = items.Select(i => i.IdProducto).ToList();

            if (ids.Count != ids.Distinct().Count())
            {
                throw new ArgumentException("No se puede asignar el mismo producto más de una vez.");
            }

            var productos = await _menuDiarioRepository.GetProductosByIdsAsync(ids);

            if (productos.Count != ids.Count)
            {
                throw new ArgumentException("Uno o más productos no existen.");
            }

            if (productos.Any(p => !p.Activo || !p.Categoria.Activo))
            {
                throw new ArgumentException("No se pueden asignar productos inactivos.");
            }

            return productos.ToDictionary(p => p.Id);
        }
    }
}