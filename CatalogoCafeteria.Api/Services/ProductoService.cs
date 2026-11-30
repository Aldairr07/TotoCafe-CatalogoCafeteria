using CatalogoCafeteria.Api.Contracts.Repositories;
using CatalogoCafeteria.Api.Contracts.Services;
using CatalogoCafeteria.Api.Models;
using CatalogoCafeteria.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CatalogoCafeteria.Api.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _productoRepository;
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly ILogger<ProductoService> _logger;

        public ProductoService(
            IProductoRepository productoRepository,
            ICategoriaRepository categoriaRepository,
            ILogger<ProductoService> logger)
        {
            this._productoRepository = productoRepository;
            this._categoriaRepository = categoriaRepository;
            this._logger = logger;
        }

        public async Task<Producto> CreateProductoAsync(ProductoDto producto)
        {
            ValidarDatosProducto(producto);

            var categoria = await _categoriaRepository.GetCategoriaByIdAsync(producto.IdCategoria);

            if (categoria == null)
            {
                throw new ArgumentException("La categoría seleccionada no existe");
            }

            if (!categoria.Activo)
            {
                throw new ArgumentException("La categoría seleccionada está inactiva");
            }

            var product = new Producto
            {
                Nombre = producto.Nombre.Trim(),
                Descripcion = producto.Descripcion?.Trim(),
                Precio = producto.Precio,
                ImagenUrl = producto.ImagenUrl?.Trim(),
                CategoriaId = producto.IdCategoria,
                Activo = true
            };

            try
            {
                var creado = await _productoRepository.CreateProductoAsync(product);
                _logger.LogInformation(
                    "Producto creado correctamente: {ProductoId} ({Nombre})",
                    creado.Id,
                    creado.Nombre);
                return creado;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "Error de base de datos al crear el producto '{Nombre}' (Categoría {CategoriaId}).",
                    product.Nombre,
                    product.CategoriaId);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error inesperado al guardar el nuevo producto '{Nombre}'.",
                    product.Nombre);
                throw;
            }
        }

        public async Task<IEnumerable<Producto>> GetProductosPublicosAsync()
        {
            return await _productoRepository.GetProductosPublicosAsync();
        }

        public async Task<IEnumerable<Producto>> GetProductosAdminAsync()
        {
            return await _productoRepository.GetProductosAdminAsync();
        }

        public async Task<Producto?> GetProductoByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("El ID del producto no es válido.");
            }

            return await _productoRepository.GetProductoByIdAsync(id);
        }

        public async Task<Producto?> GetProductoPublicoByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("El ID del producto no es válido.");
            }

            return await _productoRepository.GetProductoPublicoByIdAsync(id);
        }

        public async Task<Producto> UpdateProductoAsync(int id, ProductoDto productoDto)
        {
            if (id <= 0)
            {
                throw new ArgumentException("El ID del producto no es válido.");
            }

            var productoExistente = await _productoRepository.GetProductoByIdAsync(id);

            if (productoExistente == null)
            {
                throw new KeyNotFoundException($"No se encontró el producto con ID {id}.");
            }

            ValidarDatosProducto(productoDto);

            var categoria = await _categoriaRepository.GetCategoriaByIdAsync(productoDto.IdCategoria);

            if (categoria == null)
            {
                throw new ArgumentException("La categoría seleccionada no existe.");
            }

            if (!categoria.Activo)
            {
                throw new ArgumentException("No se puede asignar una categoría inactiva al producto.");
            }

            // Actualizar campos permitidos según las reglas del modelo
            productoExistente.Nombre = productoDto.Nombre.Trim();
            productoExistente.Descripcion = productoDto.Descripcion?.Trim();
            productoExistente.Precio = productoDto.Precio;
            productoExistente.ImagenUrl = productoDto.ImagenUrl?.Trim();
            productoExistente.CategoriaId = productoDto.IdCategoria;
            productoExistente.Activo = productoDto.Activo;

            try
            {
                var actualizado = await _productoRepository.UpdateProductoAsync(productoExistente);
                _logger.LogInformation(
                    "Producto actualizado correctamente: {ProductoId} ({Nombre})",
                    actualizado.Id,
                    actualizado.Nombre);
                return actualizado;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "Error de base de datos al actualizar el producto {ProductoId}.",
                    id);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error inesperado al actualizar el producto {ProductoId}.",
                    id);
                throw;
            }
        }

        public async Task<Producto> DesactivarProductoAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("El ID del producto no es válido.");
            }

            var productoExistente = await _productoRepository.GetProductoByIdAsync(id);

            if (productoExistente == null)
            {
                throw new KeyNotFoundException($"No se encontró el producto con ID {id}.");
            }

            // Aplicar baja lógica sin eliminar físicamente el registro
            productoExistente.Activo = false;

            try
            {
                var desactivado = await _productoRepository.UpdateProductoAsync(productoExistente);
                _logger.LogInformation(
                    "Producto desactivado correctamente: {ProductoId} ({Nombre})",
                    desactivado.Id,
                    desactivado.Nombre);
                return desactivado;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(
                    ex,
                    "Error de base de datos al desactivar el producto {ProductoId}.",
                    id);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error inesperado al desactivar el producto {ProductoId}.",
                    id);
                throw;
            }
        }

        private static void ValidarDatosProducto(ProductoDto producto)
        {
            if (string.IsNullOrWhiteSpace(producto.Nombre))
            {
                throw new ArgumentException("El nombre del producto es obligatorio.");
            }

            if (producto.Nombre.Trim().Length > 150)
            {
                throw new ArgumentException("El nombre del producto no puede superar 150 caracteres.");
            }

            if (producto.Descripcion?.Length > 500)
            {
                throw new ArgumentException("La descripción no puede superar 500 caracteres.");
            }

            if (producto.Precio <= 0 || producto.Precio > 9999.99m)
            {
                throw new ArgumentException("El precio debe ser mayor a 0 y no exceder 9999.99.");
            }

            if (producto.ImagenUrl?.Length > 300)
            {
                throw new ArgumentException("La URL de la imagen no puede superar 300 caracteres.");
            }
        }
    }
}