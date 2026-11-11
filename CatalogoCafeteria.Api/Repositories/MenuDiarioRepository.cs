using CatalogoCafeteria.Api.Contracts.Repositories;
using CatalogoCafeteria.Api.Data;
using CatalogoCafeteria.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogoCafeteria.Api.Repositories
{
    public class MenuDiarioRepository : IMenuDiarioRepository
    {
        private readonly ApplicationDbContext _db;

        public MenuDiarioRepository(ApplicationDbContext db)
        {
            _db = db;
        }
        public async Task<MenuDiario?> GetMenuPublicoByFechaAsync(DateOnly fecha)
        {
            // Menú activo con solo productos disponibles
            return await _db.MenuDiarios
                .AsNoTracking()
                .Include(m => m.Detalles.Where(d =>
                        d.Disponible &&
                        d.Producto.Activo &&
                        d.Producto.Categoria.Activo))
                    .ThenInclude(d => d.Producto)
                        .ThenInclude(p => p.Categoria)
                .FirstOrDefaultAsync(m => m.Fecha == fecha && m.Activo);
        }

        public async Task<MenuDiario?> GetMenuCompletoByFechaAsync(DateOnly fecha)
        {
            // Menú completo para la respuesta de crear y actualizar
            return await _db.MenuDiarios
                .AsNoTracking()
                .Include(m => m.CreadoPor)
                .Include(m => m.Detalles)
                    .ThenInclude(d => d.Producto)
                        .ThenInclude(p => p.Categoria)
                .FirstOrDefaultAsync(m => m.Fecha == fecha);
        }

        public async Task<MenuDiario?> GetMenuParaEditarAsync(DateOnly fecha)
        {
            return await _db.MenuDiarios
                .Include(m => m.Detalles)
                .FirstOrDefaultAsync(m => m.Fecha == fecha);
        }

        public async Task<bool> ExistsMenuByFechaAsync(DateOnly fecha)
        {
            return await _db.MenuDiarios.AnyAsync(m => m.Fecha == fecha);
        }

        public async Task<MenuDiario> CreateMenuAsync(MenuDiario menu)
        {
            await _db.MenuDiarios.AddAsync(menu);
            await _db.SaveChangesAsync();

            return menu;
        }

        public async Task UpdateMenuAsync(MenuDiario menu, IEnumerable<MenuDiarioDetalle> detallesEliminados)
        {
            // Borra los detalles quitados y guarda los cambios
            _db.MenuDiarioDetalles.RemoveRange(detallesEliminados);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Producto>> GetProductosByIdsAsync(List<int> ids)
        {
            return await _db.Productos
                .AsNoTracking()
                .Include(p => p.Categoria)
                .Where(p => ids.Contains(p.Id))
                .ToListAsync();
        }
    }
}
