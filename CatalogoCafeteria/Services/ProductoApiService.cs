using CatalogoCafeteria.Models;
using CatalogoCafeteria.Shared.DTOs;
using Microsoft.AspNetCore.Components.Forms;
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

        public async Task<(bool Exito, string Mensaje, List<ProductoCatalogo> Productos)> ObtenerProductosAsync()
        {
            try
            {
                var productos = await _httpClient.GetFromJsonAsync<List<ProductoCatalogo>>(
                    "api/Productos");

                return (true, "Catálogo cargado correctamente.",
                    productos ?? new List<ProductoCatalogo>());
            }
            catch (HttpRequestException)
            {
                return (false,
                    "No se pudo establecer comunicación con la API.",
                    new List<ProductoCatalogo>());
            }
            catch (TaskCanceledException)
            {
                return (false,
                    "La solicitud tardó demasiado tiempo.",
                    new List<ProductoCatalogo>());
            }
            catch (JsonException)
            {
                return (false,
                    "La respuesta de la API no es válida.",
                    new List<ProductoCatalogo>());
            }
        }

        public async Task<(bool Exito, string Mensaje, ProductoCatalogo? Producto)> ObtenerProductoPublicoPorIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync(
                    $"api/Productos/publico/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var producto = await response.Content
                        .ReadFromJsonAsync<ProductoCatalogo>();

                    return (true, "Producto cargado correctamente.", producto);
                }

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return (false,
                        $"No se encontró el producto con ID {id}.", null);
                }

                return (false,
                    $"No se pudo obtener el producto. Código HTTP: {(int)response.StatusCode}.",
                    null);
            }
            catch (HttpRequestException)
            {
                return (false,
                    "No se pudo establecer comunicación con la API.", null);
            }
            catch (TaskCanceledException)
            {
                return (false,
                    "La solicitud tardó demasiado tiempo.", null);
            }
            catch (JsonException)
            {
                return (false,
                    "La respuesta de la API no es válida.", null);
            }
        }

        public async Task<(bool Exito, string Mensaje, List<ProductoDto> Productos)> ObtenerProductosAdminAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/Productos/admin");

                if (response.IsSuccessStatusCode)
                {
                    var contenido = await response.Content.ReadAsStringAsync();
                    var productos = new List<ProductoDto>();

                    using var documento = JsonDocument.Parse(contenido);
                    if (documento.RootElement.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var elemento in documento.RootElement.EnumerateArray())
                        {
                            productos.Add(MapearProductoDto(elemento));
                        }
                    }

                    return (true, "Productos cargados correctamente.", productos);
                }

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    return (false, "Debes iniciar sesión para consultar el catálogo administrativo.", new List<ProductoDto>());
                }

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    return (false, "No tienes permisos de administrador para acceder a esta información.", new List<ProductoDto>());
                }

                var errorMsg = await ExtraerMensajeErrorAsync(
                    response,
                    $"No se pudo cargar el listado de productos. Código HTTP: {(int)response.StatusCode}.");

                return (false, errorMsg, new List<ProductoDto>());
            }
            catch (HttpRequestException)
            {
                return (false, "No se pudo establecer comunicación con la API.", new List<ProductoDto>());
            }
            catch (TaskCanceledException)
            {
                return (false, "La solicitud tardó demasiado tiempo.", new List<ProductoDto>());
            }
        }

        public async Task<(bool Exito, string Mensaje, ProductoDto? Producto)> ObtenerProductoPorIdAsync(int idProducto)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/Productos/{idProducto}");

                if (response.IsSuccessStatusCode)
                {
                    var contenido = await response.Content.ReadAsStringAsync();
                    using var documento = JsonDocument.Parse(contenido);
                    var producto = MapearProductoDto(documento.RootElement);

                    return (true, "Producto cargado correctamente.", producto);
                }

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    return (false, "Debes iniciar sesión para consultar el producto.", null);
                }

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    return (false, "No tienes permisos de administrador.", null);
                }

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    var noEncontrado = await ExtraerMensajeErrorAsync(
                        response,
                        $"No se encontró el producto con ID {idProducto}.");
                    return (false, noEncontrado, null);
                }

                var errorMsg = await ExtraerMensajeErrorAsync(
                    response,
                    $"No se pudo obtener el producto. Código HTTP: {(int)response.StatusCode}.");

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

        // ===== Reglas de validación de imágenes (iguales a las de la API, T12) =====
        public const long TamanoMaximoImagenBytes = 5 * 1024 * 1024; // 5 MB
        public static readonly string[] TiposImagenPermitidos =
            { "image/jpeg", "image/png", "image/webp" };
        public static readonly string[] ExtensionesImagenPermitidas =
            { ".jpg", ".jpeg", ".png", ".webp" };

        /// <summary>Valida el archivo en el cliente. Devuelve null si es válido.</summary>
        public static string? ValidarImagen(IBrowserFile archivo)
        {
            var extension = Path.GetExtension(archivo.Name).ToLowerInvariant();

            if (!ExtensionesImagenPermitidas.Contains(extension) ||
                !TiposImagenPermitidos.Contains(archivo.ContentType.ToLowerInvariant()))
            {
                return "Formato no permitido. Usa una imagen JPG, PNG o WEBP.";
            }

            if (archivo.Size == 0)
            {
                return "El archivo seleccionado está vacío.";
            }

            if (archivo.Size > TamanoMaximoImagenBytes)
            {
                return $"La imagen pesa {archivo.Size / 1024.0 / 1024.0:N1} MB y el máximo permitido es {TamanoMaximoImagenBytes / 1024 / 1024} MB.";
            }

            return null;
        }

        // POST api/Productos/{id}/imagen  (multipart/form-data, campo "archivo")
        public async Task<(bool Exito, string Mensaje, string? ImagenUrl)> SubirImagenProductoAsync(
            int idProducto,
            IBrowserFile archivo)
        {
            var errorLocal = ValidarImagen(archivo);
            if (errorLocal != null)
            {
                return (false, errorLocal, null);
            }

            try
            {
                using var contenido = new MultipartFormDataContent();
                using var stream = archivo.OpenReadStream(TamanoMaximoImagenBytes);
                var archivoContenido = new StreamContent(stream);
                archivoContenido.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue(archivo.ContentType);
                contenido.Add(archivoContenido, "archivo", archivo.Name);

                var response = await _httpClient.PostAsync(
                    $"api/Productos/{idProducto}/imagen",
                    contenido);

                if (response.IsSuccessStatusCode)
                {
                    var texto = await response.Content.ReadAsStringAsync();
                    string? url = null;

                    try
                    {
                        using var doc = JsonDocument.Parse(texto);
                        url = ObtenerTexto(doc.RootElement, "imagenUrl");
                    }
                    catch (JsonException) { }

                    return (true, "Imagen actualizada correctamente.", url);
                }

                return response.StatusCode switch
                {
                    HttpStatusCode.Unauthorized => (false, "Debes iniciar sesión para subir imágenes.", null),
                    HttpStatusCode.Forbidden => (false, "No tienes permisos de administrador.", null),
                    HttpStatusCode.NotFound => (false, await ExtraerMensajeErrorAsync(response,
                        $"No se encontró el producto con ID {idProducto}."), null),
                    HttpStatusCode.RequestEntityTooLarge => (false,
                        "La imagen supera el tamaño máximo permitido por el servidor.", null),
                    HttpStatusCode.BadRequest => (false, await ExtraerMensajeErrorAsync(response,
                        "La imagen no cumple las validaciones."), null),
                    _ => (false, $"No se pudo subir la imagen. Código HTTP: {(int)response.StatusCode}.", null)
                };
            }
            catch (IOException)
            {
                return (false, "No se pudo leer el archivo seleccionado.", null);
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

        public async Task<(bool Exito, string Mensaje, int? IdProducto)> CrearProductoAsync(
            ProductoDto producto)
        {
            try
            {
                NormalizarProducto(producto);

                var response = await _httpClient.PostAsJsonAsync(
                    "api/Productos",
                    producto);

                if (response.IsSuccessStatusCode)
                {
                    int? idCreado = null;

                    try
                    {
                        var texto = await response.Content.ReadAsStringAsync();
                        using var doc = JsonDocument.Parse(texto);

                        if (doc.RootElement.TryGetProperty("producto", out var prod) &&
                            prod.ValueKind == JsonValueKind.Object)
                        {
                            var id = ObtenerEntero(prod, "id", "idProducto");
                            if (id > 0) idCreado = id;
                        }
                    }
                    catch (JsonException) { }

                    return (true, "Producto registrado correctamente.", idCreado);
                }

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    return (false, "Debes iniciar sesión para registrar productos.", null);
                }

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    return (false, "No tienes permisos de administrador.", null);
                }

                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    var errorValidacion = await ExtraerMensajeErrorAsync(
                        response,
                        "Los datos del producto no son válidos.");
                    return (false, errorValidacion, null);
                }

                return (false,
                    $"No se pudo registrar el producto. Código HTTP: {(int)response.StatusCode}.", null);
            }
            catch (HttpRequestException)
            {
                return (false,
                    "No se pudo establecer comunicación con la API.", null);
            }
            catch (TaskCanceledException)
            {
                return (false,
                    "La solicitud tardó demasiado tiempo.", null);
            }
        }

        public async Task<(bool Exito, string Mensaje)> ActualizarProductoAsync(
            int idProducto,
            ProductoDto producto)
        {
            try
            {
                NormalizarProducto(producto);

                var response = await _httpClient.PutAsJsonAsync(
                    $"api/Productos/{idProducto}",
                    producto);

                if (response.IsSuccessStatusCode)
                {
                    var mensajeExito = await ExtraerMensajeErrorAsync(
                        response,
                        "Producto actualizado correctamente.");
                    return (true, mensajeExito);
                }

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    return (false, "Debes iniciar sesión para actualizar productos.");
                }

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    return (false, "No tienes permisos de administrador.");
                }

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    var noEncontrado = await ExtraerMensajeErrorAsync(
                        response,
                        $"No se encontró el producto con ID {idProducto}.");
                    return (false, noEncontrado);
                }

                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    var errorValidacion = await ExtraerMensajeErrorAsync(
                        response,
                        "Los datos del producto no son válidos.");
                    return (false, errorValidacion);
                }

                return (false,
                    $"No se pudo actualizar el producto. Código HTTP: {(int)response.StatusCode}.");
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

        public async Task<(bool Exito, string Mensaje)> DesactivarProductoAsync(int idProducto)
        {
            try
            {
                var request = new HttpRequestMessage(
                    HttpMethod.Patch,
                    $"api/Productos/{idProducto}/desactivar");

                var response = await _httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    var mensajeExito = await ExtraerMensajeErrorAsync(
                        response,
                        "Producto desactivado correctamente.");
                    return (true, mensajeExito);
                }

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    return (false, "Debes iniciar sesión para desactivar productos.");
                }

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    return (false, "No tienes permisos de administrador.");
                }

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    var noEncontrado = await ExtraerMensajeErrorAsync(
                        response,
                        $"No se encontró el producto con ID {idProducto}.");
                    return (false, noEncontrado);
                }

                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    var errorValidacion = await ExtraerMensajeErrorAsync(
                        response,
                        "No se pudo desactivar el producto.");
                    return (false, errorValidacion);
                }

                return (false,
                    $"No se pudo desactivar el producto. Código HTTP: {(int)response.StatusCode}.");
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

        private static void NormalizarProducto(ProductoDto producto)
        {
            producto.Nombre = producto.Nombre?.Trim() ?? string.Empty;
            producto.Descripcion = string.IsNullOrWhiteSpace(producto.Descripcion)
                ? null
                : producto.Descripcion.Trim();
            producto.ImagenUrl = string.IsNullOrWhiteSpace(producto.ImagenUrl)
                ? null
                : producto.ImagenUrl.Trim();
        }

        private static ProductoDto MapearProductoDto(JsonElement item)
        {
            int idProducto = ObtenerEntero(item, "idProducto", "id");
            int idCategoria = ObtenerEntero(item, "idCategoria", "categoriaId");
            string nombre = ObtenerTexto(item, "nombre") ?? string.Empty;
            string? descripcion = ObtenerTexto(item, "descripcion");
            decimal precio = ObtenerDecimal(item, "precio");
            string? imagenUrl = ObtenerTexto(item, "imagenUrl");
            bool activo = ObtenerBooleano(item, "activo", true);
            string? categoriaNombre = ObtenerTexto(item, "categoriaNombre");

            var dto = new ProductoDto
            {
                IdProducto = idProducto,
                IdCategoria = idCategoria,
                Nombre = nombre,
                Descripcion = descripcion,
                Precio = precio,
                ImagenUrl = imagenUrl,
                Activo = activo
            };

            if (!string.IsNullOrWhiteSpace(categoriaNombre))
            {
                bool categoriaActiva = ObtenerBooleano(item, "categoriaActivo", true);

                dto.Categoria = new CategoriaDto
                {
                    IdCategoria = idCategoria,
                    Nombre = categoriaNombre,
                    Activo = categoriaActiva
                };
            }

            return dto;
        }

        private static int ObtenerEntero(JsonElement element, params string[] nombresPropiedad)
        {
            foreach (var prop in element.EnumerateObject())
            {
                foreach (var buscado in nombresPropiedad)
                {
                    if (string.Equals(prop.Name, buscado, StringComparison.OrdinalIgnoreCase) &&
                        prop.Value.ValueKind == JsonValueKind.Number &&
                        prop.Value.TryGetInt32(out int valor))
                    {
                        return valor;
                    }
                }
            }
            return 0;
        }

        private static decimal ObtenerDecimal(JsonElement element, string nombrePropiedad)
        {
            foreach (var prop in element.EnumerateObject())
            {
                if (string.Equals(prop.Name, nombrePropiedad, StringComparison.OrdinalIgnoreCase) &&
                    prop.Value.ValueKind == JsonValueKind.Number &&
                    prop.Value.TryGetDecimal(out decimal valor))
                {
                    return valor;
                }
            }
            return 0m;
        }

        private static bool ObtenerBooleano(JsonElement element, string nombrePropiedad, bool valorPorDefecto)
        {
            foreach (var prop in element.EnumerateObject())
            {
                if (string.Equals(prop.Name, nombrePropiedad, StringComparison.OrdinalIgnoreCase))
                {
                    if (prop.Value.ValueKind == JsonValueKind.True) return true;
                    if (prop.Value.ValueKind == JsonValueKind.False) return false;
                }
            }
            return valorPorDefecto;
        }

        private static string? ObtenerTexto(JsonElement element, string nombrePropiedad)
        {
            foreach (var prop in element.EnumerateObject())
            {
                if (string.Equals(prop.Name, nombrePropiedad, StringComparison.OrdinalIgnoreCase) &&
                    prop.Value.ValueKind == JsonValueKind.String)
                {
                    return prop.Value.GetString();
                }
            }
            return null;
        }

        private static async Task<string> ExtraerMensajeErrorAsync(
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

                if (documento.RootElement.TryGetProperty("mensaje", out var mensaje) &&
                    mensaje.ValueKind == JsonValueKind.String)
                {
                    return mensaje.GetString() ?? mensajePorDefecto;
                }

                if (documento.RootElement.TryGetProperty("errors", out var errors) &&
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
}
