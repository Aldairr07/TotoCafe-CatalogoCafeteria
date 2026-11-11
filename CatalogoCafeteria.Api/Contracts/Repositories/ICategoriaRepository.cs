using CatalogoCafeteria.Api.Models;

namespace CatalogoCafeteria.Api.Contracts.Repositories;

public interface ICategoriaRepository
{
    Task<Categoria?> GetCategoriaByIdAsync(int id);
    Task<IEnumerable<Categoria>> GetCategoriasPublicasAsync();
    Task<IEnumerable<Categoria>> GetCategoriasAdminAsync();

    Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null);

    Task<Categoria> CrearCategoriaAsync(Categoria categoria);
    Task<Categoria> ActualizarCategoriaAsync(Categoria categoria);
}