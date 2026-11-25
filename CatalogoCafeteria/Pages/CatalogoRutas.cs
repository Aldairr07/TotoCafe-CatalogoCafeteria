using System.Globalization;

namespace CatalogoCafeteria.Pages
{
    /// <summary>
    /// Construye y lee las URLs públicas del catálogo para que los filtros sean
    /// compartibles y el botón "Volver" del navegador conserve la navegación.
    /// </summary>
    internal static class CatalogoRutas
    {
        internal const string RutaCatalogo = "/catalogo";

        internal static string ConstruirCatalogo(
            int? categoria,
            string? busqueda,
            bool soloMenuDelDia,
            DateOnly fecha)
        {
            return RutaCatalogo + ConstruirQuery(categoria, busqueda, soloMenuDelDia, fecha);
        }

        internal static string ConstruirProducto(
            int idProducto,
            int? categoria,
            string? busqueda,
            bool soloMenuDelDia,
            DateOnly fecha)
        {
            return $"/producto/{idProducto}" +
                ConstruirQuery(categoria, busqueda, soloMenuDelDia, fecha);
        }

        internal static IReadOnlyDictionary<string, string?> LeerParametros(string uri)
        {
            var parametros = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

            var inicio = uri.IndexOf('?');
            if (inicio < 0)
            {
                return parametros;
            }

            var query = uri[(inicio + 1)..];
            var fin = query.IndexOf('#');
            if (fin >= 0)
            {
                query = query[..fin];
            }

            foreach (var par in query.Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                var separador = par.IndexOf('=');
                var clave = separador < 0 ? par : par[..separador];
                var valor = separador < 0 ? null : par[(separador + 1)..];

                if (string.IsNullOrWhiteSpace(clave))
                {
                    continue;
                }

                parametros[Decodificar(clave)] = valor is null ? null : Decodificar(valor);
            }

            return parametros;
        }

        internal static int? ObtenerCategoria(string? valor)
        {
            return int.TryParse(valor, NumberStyles.None, CultureInfo.InvariantCulture, out var id)
                ? id
                : null;
        }

        internal static DateOnly ObtenerFecha(string? valor)
        {
            return DateOnly.TryParseExact(
                valor,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var fecha)
                ? fecha
                : DateOnly.FromDateTime(DateTime.Today);
        }

        private static string ConstruirQuery(
            int? categoria,
            string? busqueda,
            bool soloMenuDelDia,
            DateOnly fecha)
        {
            var partes = new List<string>();

            Agregar(partes, "categoria", categoria?.ToString(CultureInfo.InvariantCulture));
            Agregar(partes, "buscar", string.IsNullOrWhiteSpace(busqueda) ? null : busqueda.Trim());

            if (soloMenuDelDia)
            {
                Agregar(partes, "vista", "menu");

                if (fecha != DateOnly.FromDateTime(DateTime.Today))
                {
                    Agregar(partes, "fecha", fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                }
            }

            return partes.Count == 0 ? string.Empty : $"?{string.Join('&', partes)}";
        }

        private static void Agregar(List<string> partes, string clave, string? valor)
        {
            if (!string.IsNullOrWhiteSpace(valor))
            {
                partes.Add($"{clave}={Uri.EscapeDataString(valor)}");
            }
        }

        private static string Decodificar(string valor)
        {
            try
            {
                return Uri.UnescapeDataString(valor.Replace('+', ' '));
            }
            catch (UriFormatException)
            {
                return valor;
            }
        }
    }
}
