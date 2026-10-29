using CatalogoCafeteria.Api.Models;
using CatalogoCafeteria.Shared.DTOs;

namespace CatalogoCafeteria.Api.Contracts.Services
{
    public interface IProductoService
    {
        Task<Producto> CreateProductoAsync(ProductoDto producto);

    }
}
