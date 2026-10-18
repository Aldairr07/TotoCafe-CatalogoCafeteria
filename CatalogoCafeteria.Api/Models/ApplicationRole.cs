using Microsoft.AspNetCore.Identity;

namespace CatalogoCafeteria.Api.Models;

public class ApplicationRole : IdentityRole<string>
{
    public ApplicationRole()
    {
        Id = Guid.NewGuid().ToString();
    }

    public string? Descripcion { get; set; }
}