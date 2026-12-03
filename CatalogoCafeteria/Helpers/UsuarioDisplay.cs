using System.Security.Claims;

namespace CatalogoCafeteria.Helpers;

/// <summary>
/// Obtiene el nombre con el que se saluda al usuario autenticado,
/// evitando mostrar su correo electrónico.
/// </summary>
internal static class UsuarioDisplay
{
    internal static string ObtenerNombre(
        ClaimsPrincipal usuario,
        string porDefecto = "Usuario")
    {
        string?[] posiblesNombres =
        {
            usuario.FindFirst("NombreCompleto")?.Value,
            usuario.FindFirst("nombreCompleto")?.Value,
            usuario.FindFirst(ClaimTypes.GivenName)?.Value,
            usuario.FindFirst("given_name")?.Value,
            usuario.FindFirst("name")?.Value,
            usuario.FindFirst(ClaimTypes.Name)?.Value,
            usuario.Identity?.Name
        };

        foreach (var nombre in posiblesNombres)
        {
            if (!string.IsNullOrWhiteSpace(nombre)
                && !nombre.Contains('@'))
            {
                return nombre.Trim();
            }
        }

        return porDefecto;
    }
}
