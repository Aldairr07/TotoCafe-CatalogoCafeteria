using CatalogoCafeteria.Api.Contracts.Repositories;
using CatalogoCafeteria.Api.Data;
using CatalogoCafeteria.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogoCafeteria.Api.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly ApplicationDbContext _db;

        public CategoriaRepository(ApplicationDbContext db)
        {
           _db = db;
        }
        public async Task<Categoria?> GetCategoriaByIdAsync(int categoriaId)
        {
            return await _db.Categorias.FirstOrDefaultAsync(c => c.Id == categoriaId);
        }
    }
}
