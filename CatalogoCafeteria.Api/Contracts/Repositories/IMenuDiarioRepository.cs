using CatalogoCafeteria.Api.Models;

namespace CatalogoCafeteria.Api.Contracts.Repositories
{
    public interface IMenuDiarioRepository
    {
        Task<MenuDiario?> GetMenuPublicoByFechaAsync(DateOnly fecha);
        Task<MenuDiario?> GetMenuCompletoByFechaAsync(DateOnly fecha);
        Task<MenuDiario?> GetMenuParaEditarAsync(DateOnly fecha);
        Task<bool> ExistsMenuByFechaAsync(DateOnly fecha);
        Task<MenuDiario> CreateMenuAsync(MenuDiario menu);
        Task UpdateMenuAsync(MenuDiario menu, IEnumerable<MenuDiarioDetalle> detallesEliminados);
        Task<List<Producto>> GetProductosByIdsAsync(List<int> ids);

    }
}
