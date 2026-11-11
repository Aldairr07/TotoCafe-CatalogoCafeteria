using CatalogoCafeteria.Api.Models;
using CatalogoCafeteria.Shared.DTOs;

namespace CatalogoCafeteria.Api.Contracts.Services;

public interface ICategoriaService
{
    Task<Categoria?> GetCategoriaByIdAsync(int id);
    Task<IEnumerable<Categoria>> GetCategoriasPublicasAsync();
    Task<IEnumerable<Categoria>> GetCategoriasAdminAsync();

    Task<Categoria> CrearCategoriaAsync(CategoriaDto dto);
    Task<Categoria> ActualizarCategoriaAsync(int id, CategoriaDto dto);
    Task<Categoria> DesactivarCategoriaAsync(int id);
}