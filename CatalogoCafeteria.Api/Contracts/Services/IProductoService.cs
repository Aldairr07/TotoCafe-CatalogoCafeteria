using CatalogoCafeteria.Api.Models;
using CatalogoCafeteria.Shared.DTOs;

namespace CatalogoCafeteria.Api.Contracts.Services
{
    public interface IProductoService
    {
        Task<Producto> CreateProductoAsync(ProductoDto producto);
        Task<IEnumerable<Producto>> GetProductosPublicosAsync();
        Task<IEnumerable<Producto>> GetProductosAdminAsync();
        Task<Producto?> GetProductoByIdAsync(int id);
        Task<Producto?> GetProductoPublicoByIdAsync(int id);
        Task<Producto> UpdateProductoAsync(int id, ProductoDto producto);
        Task<Producto> DesactivarProductoAsync(int id);
    }
}