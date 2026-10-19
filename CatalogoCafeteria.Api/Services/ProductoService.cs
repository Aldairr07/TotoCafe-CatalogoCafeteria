using CatalogoCafeteria.Api.Contracts.Repositories;
using CatalogoCafeteria.Api.Contracts.Services;
using CatalogoCafeteria.Api.Models;
using CatalogoCafeteria.Shared.DTOs;

namespace CatalogoCafeteria.Api.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _productoRepository;
        private readonly ICategoriaRepository _categoriaRepository;
        public ProductoService(IProductoRepository productoRepository, ICategoriaRepository categoriaRepository)
        {
            this._productoRepository = productoRepository;
            this._categoriaRepository = categoriaRepository;
        }
        public async Task<Producto> CreateProductoAsync(ProductoDto producto)
        {
            if(string.IsNullOrWhiteSpace(producto.Nombre))
            {
                throw new ArgumentException("El nombre del producto es obligatorio");
            }

            var categoria = await _categoriaRepository.GetCategoriaByIdAsync(producto.IdCategoria);

            if (categoria == null)
            {
                throw new ArgumentException("La categoría seleccionada no existe");
            }

            if(!categoria.Activo)
            {
                throw new ArgumentException("La categoría seleccionada está inactiva");
            }

            if (producto.ImagenUrl?.Length > 300)
            {
                throw new ArgumentException(
                    "La URL de la imagen no puede superar 300 caracteres");
            }

            var product = new Producto
            {
                Nombre = producto.Nombre.Trim(),
                Descripcion = producto.Descripcion,
                Precio = producto.Precio,
                ImagenUrl = producto.ImagenUrl,
                CategoriaId = producto.IdCategoria,
                Activo = true
            };

            return await _productoRepository.CreateProductoAsync(product);
        }
    }
}
