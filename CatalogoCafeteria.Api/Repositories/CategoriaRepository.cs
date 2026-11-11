
using CatalogoCafeteria.Api.Contracts.Repositories;
using CatalogoCafeteria.Api.Data;
using CatalogoCafeteria.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogoCafeteria.Api.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly ApplicationDbContext _db;

    public CategoriaRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Categoria?> GetCategoriaByIdAsync(int id)
    {
        return await _db.Categorias
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<Categoria>> GetCategoriasPublicasAsync()
    {
        return await _db.Categorias
            .AsNoTracking()
            .Where(c => c.Activo)
            .OrderBy(c => c.Orden)
            .ThenBy(c => c.Nombre)
            .ToListAsync();
    }

    public async Task<IEnumerable<Categoria>> GetCategoriasAdminAsync()
    {
        return await _db.Categorias
            .AsNoTracking()
            .OrderBy(c => c.Orden)
            .ThenBy(c => c.Nombre)
            .ToListAsync();
    }

    public async Task<bool> ExisteNombreAsync(
        string nombre, int? excluirId = null)
    {
        return await _db.Categorias.AnyAsync(c =>
            c.Nombre == nombre &&
            (!excluirId.HasValue || c.Id != excluirId.Value));
    }

    public async Task<Categoria> CrearCategoriaAsync(Categoria categoria)
    {
        await _db.Categorias.AddAsync(categoria);
        await _db.SaveChangesAsync();

        return categoria;
    }

    public async Task<Categoria> ActualizarCategoriaAsync(Categoria categoria)
    {
        await _db.SaveChangesAsync();
        return categoria;
    }
}
