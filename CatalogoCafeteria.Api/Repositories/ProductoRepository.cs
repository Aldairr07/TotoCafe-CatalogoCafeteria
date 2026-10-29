using CatalogoCafeteria.Api.Contracts.Repositories;
using CatalogoCafeteria.Api.Data;
using CatalogoCafeteria.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogoCafeteria.Api.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly ApplicationDbContext _db;

        public ProductoRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<Producto> CreateProductoAsync(Producto producto)
        {
            await _db.Productos.AddAsync(producto);
            await _db.SaveChangesAsync();

            return producto;
        }

    }
}
