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

        public async Task<IEnumerable<Producto>> GetProductosPublicosAsync()
        {
            // Solo devuelve productos activos cuya categoría también esté activa
            return await _db.Productos
                .Include(p => p.Categoria)
                .Where(p => p.Activo && p.Categoria.Activo)
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<IEnumerable<Producto>> GetProductosAdminAsync()
        {
            // Devuelve TODOS los productos (activos e inactivos) para administración
            return await _db.Productos
                .Include(p => p.Categoria)
                .OrderByDescending(p => p.Id)
                .ToListAsync();
        }

        public async Task<Producto?> GetProductoByIdAsync(int id)
        {
            return await _db.Productos
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Producto?> GetProductoPublicoByIdAsync(int id)
        {
            // Solo devuelve el producto si está activo y su categoría también
            return await _db.Productos
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(p => p.Id == id && p.Activo && p.Categoria.Activo);
        }

        public async Task<Producto> UpdateProductoAsync(Producto producto)
        {
            _db.Productos.Update(producto);
            await _db.SaveChangesAsync();

            return producto;
        }
    }
}