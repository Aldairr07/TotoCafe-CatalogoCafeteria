using CatalogoCafeteria.Api.Models;

namespace CatalogoCafeteria.Api.Contracts.Services
{
    public interface IProductoService
    {
        Task<Producto> CreateProductoAsync(Producto producto);

    }
}
