using Microsoft.AspNetCore.Identity;

namespace CatalogoCafeteria.Api.Models;

public class ApplicationRole : IdentityRole<string>
{
    public string? Descripcion { get; set; }
}