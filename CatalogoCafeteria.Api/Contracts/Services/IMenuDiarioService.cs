using CatalogoCafeteria.Api.Models;
using CatalogoCafeteria.Shared.DTOs;

namespace CatalogoCafeteria.Api.Contracts.Services
{
    public interface IMenuDiarioService
    {
        Task<MenuDiario?> GetMenuPublicoByFechaAsync(DateOnly fecha);
        Task<MenuDiario?> GetMenuAdminByFechaAsync(DateOnly fecha);
        Task<MenuDiario> CreateMenuAsync(CrearMenuDiarioDto menuDto, string usuarioId);
        Task<MenuDiario> UpdateMenuAsync(DateOnly fecha, ActualizarMenuDiarioDto menuDto);

    }
}
