using CatalogoCafeteria.Api.Models;

namespace CatalogoCafeteria.Api.Contracts.Services
{
    public interface ICategoriaService
    {
        Task<Categoria?> GetCategoriaByIdAsync(int categoriaId);

        Task<IEnumerable<Categoria>> GetCategoriasPublicasAsync();
    }
}