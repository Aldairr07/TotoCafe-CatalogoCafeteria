using CatalogoCafeteria.Api.Models;

namespace CatalogoCafeteria.Api.Contracts.Repositories
{
    public interface IProductoRepository
    {
        Task <Producto> CreateProductoAsync (Producto producto);
    }
}
