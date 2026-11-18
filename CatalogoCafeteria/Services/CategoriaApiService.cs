using CatalogoCafeteria.Shared.DTOs;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace CatalogoCafeteria.Services;

/// <summary>
/// Servicio HTTP reutilizable para la administración de categorías del catálogo.
/// </summary>
public class CategoriaApiService
{
    private readonly HttpClient _httpClient;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public CategoriaApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Consulta todas las categorías (activas e inactivas) para su administración.
    /// </summary>
    public async Task<(bool Exito, string Mensaje, List<CategoriaDto> Categorias)> ObtenerCategoriasAdminAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/Categorias/admin");

            if (response.IsSuccessStatusCode)
            {
                var categorias = await response.Content
                    .ReadFromJsonAsync<List<CategoriaDto>>(JsonOptions);

                return (true, "Categorías cargadas correctamente.",
                    categorias ?? new List<CategoriaDto>());
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return (false,
                    "Debes iniciar sesión para consultar las categorías.",
                    new List<CategoriaDto>());
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                return (false,
                    "No tienes permisos de administrador para acceder a esta información.",
                    new List<CategoriaDto>());
            }

            var errorMsg = await ExtraerMensajeAsync(
                response,
                $"No se pudo cargar el listado de categorías. Código HTTP: {(int)response.StatusCode}.");

            return (false, errorMsg, new List<CategoriaDto>());
        }
        catch (HttpRequestException)
        {
            return (false, "No se pudo establecer comunicación con la API.",
                new List<CategoriaDto>());
        }
        catch (TaskCanceledException)
        {
            return (false, "La solicitud tardó demasiado tiempo.",
                new List<CategoriaDto>());
        }
        catch (JsonException)
        {
            return (false, "La respuesta de la API no es válida.",
                new List<CategoriaDto>());
        }
    }

    /// <summary>
    /// Consulta una categoría por su identificador.
    /// </summary>
    public async Task<(bool Exito, string Mensaje, CategoriaDto? Categoria)> ObtenerCategoriaPorIdAsync(
        int idCategoria)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/Categorias/{idCategoria}");

            if (response.IsSuccessStatusCode)
            {
                var categoria = await response.Content
                    .ReadFromJsonAsync<CategoriaDto>(JsonOptions);

                return (true, "Categoría cargada correctamente.", categoria);
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return (false, "Debes iniciar sesión para consultar la categoría.", null);
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                return (false, "No tienes permisos de administrador.", null);
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                var noEncontrado = await ExtraerMensajeAsync(
                    response,
                    $"No se encontró la categoría con ID {idCategoria}.");
                return (false, noEncontrado, null);
            }

            var errorMsg = await ExtraerMensajeAsync(
                response,
                $"No se pudo obtener la categoría. Código HTTP: {(int)response.StatusCode}.");

            return (false, errorMsg, null);
        }
        catch (HttpRequestException)
        {
            return (false, "No se pudo establecer comunicación con la API.", null);
        }
        catch (TaskCanceledException)
        {
            return (false, "La solicitud tardó demasiado tiempo.", null);
        }
        catch (JsonException)
        {
            return (false, "La respuesta de la API no es válida.", null);
        }
    }

    /// <summary>
    /// Registra una nueva categoría. El servidor la crea siempre como activa.
    /// </summary>
    public async Task<(bool Exito, string Mensaje, CategoriaDto? Categoria)> CrearCategoriaAsync(
        CategoriaDto categoria)
    {
        try
        {
            NormalizarCategoria(categoria);

            var response = await _httpClient.PostAsJsonAsync("api/Categorias", categoria);

            if (response.IsSuccessStatusCode)
            {
                var (mensaje, creada) = await ExtraerRespuestaGuardadoAsync(
                    response,
                    "Categoría registrada correctamente.");

                return (true, mensaje, creada);
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return (false, "Debes iniciar sesión para registrar categorías.", null);
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                return (false, "No tienes permisos de administrador.", null);
            }

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                var conflicto = await ExtraerMensajeAsync(
                    response,
                    "Ya existe una categoría con ese nombre.");
                return (false, conflicto, null);
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                var errorValidacion = await ExtraerMensajeAsync(
                    response,
                    "Los datos de la categoría no son válidos.");
                return (false, errorValidacion, null);
            }

            return (false,
                $"No se pudo registrar la categoría. Código HTTP: {(int)response.StatusCode}.",
                null);
        }
        catch (HttpRequestException)
        {
            return (false, "No se pudo establecer comunicación con la API.", null);
        }
        catch (TaskCanceledException)
        {
            return (false, "La solicitud tardó demasiado tiempo.", null);
        }
    }

    /// <summary>
    /// Actualiza el nombre, la descripción y el orden de una categoría existente.
    /// El estado activo no se modifica desde este endpoint.
    /// </summary>
    public async Task<(bool Exito, string Mensaje, CategoriaDto? Categoria)> ActualizarCategoriaAsync(
        int idCategoria,
        CategoriaDto categoria)
    {
        try
        {
            NormalizarCategoria(categoria);

            var response = await _httpClient.PutAsJsonAsync(
                $"api/Categorias/{idCategoria}",
                categoria);

            if (response.IsSuccessStatusCode)
            {
                var (mensaje, actualizada) = await ExtraerRespuestaGuardadoAsync(
                    response,
                    "Categoría actualizada correctamente.");

                return (true, mensaje, actualizada);
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return (false, "Debes iniciar sesión para actualizar categorías.", null);
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                return (false, "No tienes permisos de administrador.", null);
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                var noEncontrado = await ExtraerMensajeAsync(
                    response,
                    $"No se encontró la categoría con ID {idCategoria}.");
                return (false, noEncontrado, null);
            }

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                var conflicto = await ExtraerMensajeAsync(
                    response,
                    "Ya existe otra categoría con ese nombre.");
                return (false, conflicto, null);
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                var errorValidacion = await ExtraerMensajeAsync(
                    response,
                    "Los datos de la categoría no son válidos.");
                return (false, errorValidacion, null);
            }

            return (false,
                $"No se pudo actualizar la categoría. Código HTTP: {(int)response.StatusCode}.",
                null);
        }
        catch (HttpRequestException)
        {
            return (false, "No se pudo establecer comunicación con la API.", null);
        }
        catch (TaskCanceledException)
        {
            return (false, "La solicitud tardó demasiado tiempo.", null);
        }
    }

    /// <summary>
    /// Aplica una baja lógica (Activo = false) a la categoría indicada.
    /// </summary>
    public async Task<(bool Exito, string Mensaje, CategoriaDto? Categoria)> DesactivarCategoriaAsync(
        int idCategoria)
    {
        try
        {
            var request = new HttpRequestMessage(
                HttpMethod.Patch,
                $"api/Categorias/{idCategoria}/desactivar");

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var (mensaje, desactivada) = await ExtraerRespuestaGuardadoAsync(
                    response,
                    "Categoría desactivada correctamente.");

                return (true, mensaje, desactivada);
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return (false, "Debes iniciar sesión para desactivar categorías.", null);
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                return (false, "No tienes permisos de administrador.", null);
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                var noEncontrado = await ExtraerMensajeAsync(
                    response,
                    $"No se encontró la categoría con ID {idCategoria}.");
                return (false, noEncontrado, null);
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                var errorValidacion = await ExtraerMensajeAsync(
                    response,
                    "No se pudo desactivar la categoría.");
                return (false, errorValidacion, null);
            }

            return (false,
                $"No se pudo desactivar la categoría. Código HTTP: {(int)response.StatusCode}.",
                null);
        }
        catch (HttpRequestException)
        {
            return (false, "No se pudo establecer comunicación con la API.", null);
        }
        catch (TaskCanceledException)
        {
            return (false, "La solicitud tardó demasiado tiempo.", null);
        }
    }

    private static void NormalizarCategoria(CategoriaDto categoria)
    {
        categoria.Nombre = categoria.Nombre?.Trim() ?? string.Empty;
        categoria.Descripcion = string.IsNullOrWhiteSpace(categoria.Descripcion)
            ? null
            : categoria.Descripcion.Trim();
    }

    private static async Task<(string Mensaje, CategoriaDto? Categoria)> ExtraerRespuestaGuardadoAsync(
        HttpResponseMessage response,
        string mensajePorDefecto)
    {
        var contenido = await response.Content.ReadAsStringAsync();

        if (string.IsNullOrWhiteSpace(contenido))
        {
            return (mensajePorDefecto, null);
        }

        try
        {
            using var documento = JsonDocument.Parse(contenido);
            var root = documento.RootElement;

            var mensaje = mensajePorDefecto;

            if (root.TryGetProperty("mensaje", out var propMensaje) &&
                propMensaje.ValueKind == JsonValueKind.String &&
                !string.IsNullOrWhiteSpace(propMensaje.GetString()))
            {
                mensaje = propMensaje.GetString()!;
            }

            CategoriaDto? categoria = null;

            if (root.TryGetProperty("categoria", out var propCategoria) &&
                propCategoria.ValueKind == JsonValueKind.Object)
            {
                categoria = propCategoria.Deserialize<CategoriaDto>(JsonOptions);
            }
            else if (root.TryGetProperty("idCategoria", out _))
            {
                categoria = root.Deserialize<CategoriaDto>(JsonOptions);
            }

            return (mensaje, categoria);
        }
        catch (JsonException)
        {
            return (mensajePorDefecto, null);
        }
    }

    private static async Task<string> ExtraerMensajeAsync(
        HttpResponseMessage response,
        string mensajePorDefecto)
    {
        var contenido = await response.Content.ReadAsStringAsync();

        if (string.IsNullOrWhiteSpace(contenido))
        {
            return mensajePorDefecto;
        }

        try
        {
            using var documento = JsonDocument.Parse(contenido);
            var root = documento.RootElement;

            if (root.TryGetProperty("mensaje", out var mensaje) &&
                mensaje.ValueKind == JsonValueKind.String &&
                !string.IsNullOrWhiteSpace(mensaje.GetString()))
            {
                return mensaje.GetString()!;
            }

            if (root.TryGetProperty("errors", out var errors) &&
                errors.ValueKind == JsonValueKind.Object)
            {
                var listaErrores = new List<string>();

                foreach (var campo in errors.EnumerateObject())
                {
                    if (campo.Value.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var err in campo.Value.EnumerateArray())
                        {
                            var texto = err.GetString();
                            if (!string.IsNullOrWhiteSpace(texto))
                            {
                                listaErrores.Add(texto);
                            }
                        }
                    }
                }

                if (listaErrores.Count > 0)
                {
                    return string.Join(" ", listaErrores);
                }
            }
        }
        catch (JsonException)
        {
        }

        return mensajePorDefecto;
    }
}
