using CatalogoCafeteria.Api.Models;

namespace CatalogoCafeteria.Api.Contracts.Repositories
{
    public interface IProductoRepository
    {
        Task<Producto> CreateProductoAsync(Producto producto);
        Task<IEnumerable<Producto>> GetProductosPublicosAsync();
        Task<IEnumerable<Producto>> GetProductosAdminAsync();
        Task<Producto?> GetProductoByIdAsync(int id);
        Task<Producto?> GetProductoPublicoByIdAsync(int id);
        Task<Producto> UpdateProductoAsync(Producto producto);
    }
}