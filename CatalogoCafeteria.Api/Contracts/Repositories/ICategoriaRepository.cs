using CatalogoCafeteria.Api.Models;

namespace CatalogoCafeteria.Api.Contracts.Repositories
{
    public interface ICategoriaRepository
    {
        Task<Categoria?> GetCategoriaByIdAsync(int categoriaId);

        Task<IEnumerable<Categoria>> GetCategoriasPublicasAsync();
    }
}