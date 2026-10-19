using CatalogoCafeteria.Api.Contracts.Repositories;
using CatalogoCafeteria.Api.Contracts.Services;
using CatalogoCafeteria.Api.Models;

namespace CatalogoCafeteria.Api.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _repository;

        public ProductoService(IProductoRepository repository)
        {
            this._repository = repository;
        }

        public Task<Producto> CreateProductoAsync(Producto producto)
        {
            throw new NotImplementedException();
        }
    }
}
