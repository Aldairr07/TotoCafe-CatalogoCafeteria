using CatalogoCafeteria.Api.Contracts.Repositories;
using CatalogoCafeteria.Api.Contracts.Services;
using CatalogoCafeteria.Api.Models;

namespace CatalogoCafeteria.Api.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _repository;

        public CategoriaService(ICategoriaRepository repository)
        {
            this._repository = repository;
        }
        public Task<Categoria?> GetCategoriaByIdAsync(int categoriaId)
        {
            throw new NotImplementedException();
        }
    }
}
