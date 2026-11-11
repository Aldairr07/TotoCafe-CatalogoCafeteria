using CatalogoCafeteria.Shared.DTOs;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace CatalogoCafeteria.Services;

/// <summary>
/// Servicio HTTP reutilizable para consultar, registrar y actualizar el menú diario.
/// </summary>
public class MenuDiarioApiService
{
    private readonly HttpClient _httpClient;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public MenuDiarioApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Consulta el menú público disponible para una fecha específica.
    /// </summary>
    public async Task<(bool Exito, bool NoEncontrado, string Mensaje, MenuDiarioDto? Menu)> ObtenerMenuPublicoPorFechaAsync(
        DateOnly fecha)
    {
        var fechaParam = fecha.ToString("yyyy-MM-dd");

        try
        {
            var response = await _httpClient.GetAsync($"api/MenuDiario/{fechaParam}");

            if (response.IsSuccessStatusCode)
            {
                var menu = await response.Content.ReadFromJsonAsync<MenuDiarioDto>(JsonOptions);
                return (true, false, "Menú cargado correctamente.", menu);
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                var msgNoEncontrado = await ExtraerMensajeAsync(
                    response,
                    $"No hay un menú disponible para el {fechaParam}.");
                return (false, true, msgNoEncontrado, null);
            }

            var errorMsg = await ExtraerMensajeAsync(
                response,
                $"No se pudo consultar el menú del día. Código HTTP: {(int)response.StatusCode}.");

            return (false, false, errorMsg, null);
        }
        catch (HttpRequestException)
        {
            return (false, false, "No se pudo establecer comunicación con la API.", null);
        }
        catch (TaskCanceledException)
        {
            return (false, false, "La solicitud tardó demasiado tiempo.", null);
        }
        catch (JsonException)
        {
            return (false, false, "La respuesta del servidor no tiene un formato válido.", null);
        }
    }

    /// <summary>
    /// Consulta el menú completo de una fecha para su administración (incluyendo detalles no disponibles o menú inactivo).
    /// </summary>
    public async Task<(bool Exito, bool ExisteMenu, string Mensaje, MenuDiarioDto? Menu)> ObtenerMenuAdminPorFechaAsync(
        DateOnly fecha)
    {
        var fechaParam = fecha.ToString("yyyy-MM-dd");

        try
        {
            var response = await _httpClient.GetAsync($"api/MenuDiario/admin/{fechaParam}");

            if (response.IsSuccessStatusCode)
            {
                var menu = await response.Content.ReadFromJsonAsync<MenuDiarioDto>(JsonOptions);
                return (true, menu != null, "Menú del día cargado correctamente.", menu);
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                // Respaldo al endpoint general por si el servidor aún no expone la ruta /admin/{fecha}
                var fallbackResponse = await _httpClient.GetAsync($"api/MenuDiario/{fechaParam}");

                if (fallbackResponse.IsSuccessStatusCode)
                {
                    var menuFallback = await fallbackResponse.Content.ReadFromJsonAsync<MenuDiarioDto>(JsonOptions);
                    return (true, menuFallback != null, "Menú del día cargado correctamente.", menuFallback);
                }

                return (true, false, $"Aún no hay un menú configurado para el {fechaParam}.", null);
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return (false, false, "Debes iniciar sesión para administrar el menú diario.", null);
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                return (false, false, "No tienes permisos de administrador para gestionar el menú diario.", null);
            }

            var errorMsg = await ExtraerMensajeAsync(
                response,
                $"No se pudo consultar el menú del {fechaParam}. Código HTTP: {(int)response.StatusCode}.");

            return (false, false, errorMsg, null);
        }
        catch (HttpRequestException)
        {
            return (false, false, "No se pudo establecer comunicación con la API.", null);
        }
        catch (TaskCanceledException)
        {
            return (false, false, "La solicitud tardó demasiado tiempo.", null);
        }
        catch (JsonException)
        {
            return (false, false, "La respuesta del servidor no tiene un formato válido.", null);
        }
    }

    /// <summary>
    /// Registra un nuevo menú diario para la fecha indicada.
    /// </summary>
    public async Task<(bool Exito, string Mensaje, MenuDiarioDto? Menu)> CrearMenuDiarioAsync(
        CrearMenuDiarioDto dto)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/MenuDiario", dto);

            if (response.IsSuccessStatusCode)
            {
                var (mensaje, menu) = await ExtraerRespuestaGuardadoAsync(
                    response,
                    "Menú del día registrado correctamente.");

                return (true, mensaje, menu);
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return (false, "Debes iniciar sesión para registrar el menú diario.", null);
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                return (false, "No tienes permisos de administrador para registrar el menú diario.", null);
            }

            var errorMsg = await ExtraerMensajeAsync(
                response,
                "No se pudo registrar el menú diario. Verifica los datos seleccionados.");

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
    }

    /// <summary>
    /// Actualiza la configuración del menú diario para una fecha existente.
    /// </summary>
    public async Task<(bool Exito, string Mensaje, MenuDiarioDto? Menu)> ActualizarMenuDiarioAsync(
        DateOnly fecha,
        ActualizarMenuDiarioDto dto)
    {
        var fechaParam = fecha.ToString("yyyy-MM-dd");

        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/MenuDiario/{fechaParam}", dto);

            if (response.IsSuccessStatusCode)
            {
                var (mensaje, menu) = await ExtraerRespuestaGuardadoAsync(
                    response,
                    "Menú del día actualizado correctamente.");

                return (true, mensaje, menu);
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return (false, "Debes iniciar sesión para actualizar el menú diario.", null);
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                return (false, "No tienes permisos de administrador para actualizar el menú diario.", null);
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                var noEncontrado = await ExtraerMensajeAsync(
                    response,
                    $"No existe un menú registrado para el {fechaParam}.");
                return (false, noEncontrado, null);
            }

            var errorMsg = await ExtraerMensajeAsync(
                response,
                "No se pudo actualizar el menú diario. Verifica los datos seleccionados.");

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
    }

    private static async Task<(string Mensaje, MenuDiarioDto? Menu)> ExtraerRespuestaGuardadoAsync(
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

            MenuDiarioDto? menu = null;
            if (root.TryGetProperty("menu", out var propMenu) &&
                propMenu.ValueKind == JsonValueKind.Object)
            {
                menu = propMenu.Deserialize<MenuDiarioDto>(JsonOptions);
            }
            else if (root.TryGetProperty("idMenu", out _))
            {
                menu = root.Deserialize<MenuDiarioDto>(JsonOptions);
            }

            return (mensaje, menu);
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

