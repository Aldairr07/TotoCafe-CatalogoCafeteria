namespace CatalogoCafeteria.Models;

public class LoginResponseDto
{
    public string Mensaje { get; set; } = string.Empty;

    public string Token { get; set; } = string.Empty;

    public DateTime Expira { get; set; }

    public UsuarioLoginDto? Usuario { get; set; }
}

public class UsuarioLoginDto
{
    public string Id { get; set; } = string.Empty;

    public string? NombreCompleto { get; set; }

    public string Email { get; set; } = string.Empty;

    public List<string> Roles { get; set; } = new();
}