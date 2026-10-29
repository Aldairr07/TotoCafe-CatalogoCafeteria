using CatalogoCafeteria.Shared.DTOs;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace CatalogoCafeteria.Services
{
    public class ProductoApiService
    {
        private readonly HttpClient _httpClient;

        public ProductoApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(bool Exito, string Mensaje)> CrearProductoAsync(
            ProductoDto producto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(
                    "api/Productos",
                    producto);

                if (response.IsSuccessStatusCode)
                {
                    return (true, "Producto registrado correctamente.");
                }

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    return (false, "Debes iniciar sesión para registrar productos.");
                }

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    return (false, "No tienes permisos de administrador.");
                }

                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    var contenido = await response.Content.ReadAsStringAsync();

                    try
                    {
                        using var documento = JsonDocument.Parse(contenido);

                        if (documento.RootElement.TryGetProperty(
                            "mensaje", out var mensaje))
                        {
                            return (false, mensaje.GetString()
                                ?? "Los datos del producto no son válidos.");
                        }
                    }
                    catch (JsonException)
                    {
                        
                    }

                    return (false, "Los datos del producto no son válidos.");
                }

                return (false,
                    $"No se pudo registrar el producto. Código HTTP: {(int)response.StatusCode}.");
            }
            catch (HttpRequestException)
            {
                return (false,
                    "No se pudo establecer comunicación con la API.");
            }
            catch (TaskCanceledException)
            {
                return (false,
                    "La solicitud tardó demasiado tiempo.");
            }
        }
    }
}
