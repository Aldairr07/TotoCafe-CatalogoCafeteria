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
            _repository = repository;
        }

        public async Task<Categoria?> GetCategoriaByIdAsync(int categoriaId)
        {
            if (categoriaId <= 0)
            {
                throw new ArgumentException(
                    "El ID de la categoría no es válido.");
            }

            return await _repository.GetCategoriaByIdAsync(categoriaId);
        }

        public async Task<IEnumerable<Categoria>> GetCategoriasPublicasAsync()
        {
            return await _repository.GetCategoriasPublicasAsync();
        }
    }
}