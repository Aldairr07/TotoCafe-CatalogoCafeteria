using Microsoft.AspNetCore.Identity;

namespace CatalogoCafeteria.Api.Models;

public class ApplicationUser : IdentityUser<string>
{
    public ApplicationUser()
    {
        Id = Guid.NewGuid().ToString();
    }

    public string? NombreCompleto { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

    public bool Activo { get; set; } = true;

    public virtual ICollection<MenuDiario> MenusCreados { get; set; }
        = new List<MenuDiario>();
}