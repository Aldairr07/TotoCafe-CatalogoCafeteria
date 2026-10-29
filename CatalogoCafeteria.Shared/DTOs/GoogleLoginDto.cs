
using System.ComponentModel.DataAnnotations;

namespace CatalogoCafeteria.Shared.DTOs;

public class GoogleLoginDto
{
    [Required]
    public string Credential { get; set; } = string.Empty;
}
