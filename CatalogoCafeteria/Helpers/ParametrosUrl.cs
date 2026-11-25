namespace CatalogoCafeteria.Helpers;

/// <summary>
/// Lectura sencilla de parámetros de la query string para el cliente Blazor,
/// sin depender de ensamblados de ASP.NET Core no disponibles en WebAssembly.
/// </summary>
public static class ParametrosUrl
{
    public static Dictionary<string, string> Leer(string uri)
    {
        var resultado = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        var inicio = uri.IndexOf('?');
        if (inicio < 0 || inicio == uri.Length - 1)
        {
            return resultado;
        }

        var consulta = uri[(inicio + 1)..];

        var fragmento = consulta.IndexOf('#');
        if (fragmento >= 0)
        {
            consulta = consulta[..fragmento];
        }

        foreach (var parte in consulta.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var separador = parte.IndexOf('=');
            var clave = separador >= 0 ? parte[..separador] : parte;
            var valor = separador >= 0 ? parte[(separador + 1)..] : string.Empty;

            if (string.IsNullOrWhiteSpace(clave))
            {
                continue;
            }

            resultado[Uri.UnescapeDataString(clave)] =
                Uri.UnescapeDataString(valor.Replace('+', ' '));
        }

        return resultado;
    }
}
