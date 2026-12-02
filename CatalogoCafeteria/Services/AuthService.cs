
using CatalogoCafeteria.Authentication;
using CatalogoCafeteria.Models;
using CatalogoCafeteria.Shared.DTOs;
using System.Net.Http.Json;
using LoginDto = CatalogoCafeteria.Models.LoginDto;
using LoginResponseDto = CatalogoCafeteria.Models.LoginResponseDto;

namespace CatalogoCafeteria.Services;

public class AuthService
{
    private const string MensajeSinConexion =
        "No fue posible comunicarse con el servidor. Inténtalo nuevamente.";

    private readonly HttpClient _httpClient;
    private readonly JwtAuthenticationStateProvider
        _authenticationStateProvider;

    public AuthService(
        HttpClient httpClient,
        JwtAuthenticationStateProvider authenticationStateProvider)
    {
        _httpClient = httpClient;
        _authenticationStateProvider =
            authenticationStateProvider;
    }

    // Inicio de sesión con correo y contraseña
    public async Task<(bool Exito, string Mensaje)> LoginAsync(
        LoginDto login)
    {
        HttpResponseMessage response;

        try
        {
            response = await _httpClient.PostAsJsonAsync(
                "api/Auth/login",
                login);
        }
        catch (Exception ex)
            when (ex is HttpRequestException or TaskCanceledException)
        {
            return (
                false,
                MensajeSinConexion);
        }

        if (!response.IsSuccessStatusCode)
        {
            var mensajePorDefecto =
                response.StatusCode is System.Net.HttpStatusCode.BadRequest
                    or System.Net.HttpStatusCode.Unauthorized
                    ? "Correo o contraseña incorrectos."
                    : "No se pudo iniciar sesión. Inténtalo nuevamente.";

            var mensajeError = await LeerMensajeErrorAsync(
                response,
                mensajePorDefecto);

            return (false, mensajeError);
        }

        var resultado = await response.Content
            .ReadFromJsonAsync<LoginResponseDto>();

        if (resultado == null ||
            string.IsNullOrWhiteSpace(resultado.Token))
        {
            return (
                false,
                "No se pudo obtener el token de autenticación.");
        }

        await _authenticationStateProvider
            .MarcarUsuarioAutenticadoAsync(resultado.Token);

        return (
            true,
            "Inicio de sesión correcto.");
    }

    // Inicio de sesión con Google
    public async Task<(bool Exito, string Mensaje)> LoginConGoogleAsync(
        string credential)
    {
        if (string.IsNullOrWhiteSpace(credential))
        {
            return (
                false,
                "No se recibió la credencial de Google.");
        }

        HttpResponseMessage response;

        try
        {
            response = await _httpClient.PostAsJsonAsync(
                "api/Auth/google",
                new GoogleLoginDto { Credential = credential });
        }
        catch (Exception ex)
            when (ex is HttpRequestException or TaskCanceledException)
        {
            return (false, MensajeSinConexion);
        }

        if (!response.IsSuccessStatusCode)
        {
            var mensajeError = await LeerMensajeErrorAsync(
                response,
                "No se pudo iniciar sesión con Google. Verifica tu cuenta y la configuración del servidor.");

            return (false, mensajeError);
        }

        var resultado = await response.Content
            .ReadFromJsonAsync<LoginResponseDto>();

        if (resultado == null ||
            string.IsNullOrWhiteSpace(resultado.Token))
        {
            return (
                false,
                "No se pudo obtener el token de autenticación.");
        }

        await _authenticationStateProvider
            .MarcarUsuarioAutenticadoAsync(resultado.Token);

        return (
            true,
            "Inicio de sesión con Google correcto.");
    }

    // Registro de clientes
    public async Task<(bool Exito, string Mensaje)> RegistrarAsync(
        RegistroDto registro)
    {
        HttpResponseMessage response;

        try
        {
            response = await _httpClient.PostAsJsonAsync(
                "api/Auth/registro",
                registro);
        }
        catch (Exception)
        {
            return (
                false,
                "No se pudo conectar con el servidor. Verifica tu conexión e intenta nuevamente.");
        }

        RegistroRespuesta? resultado = null;

        try
        {
            resultado = await response.Content
                .ReadFromJsonAsync<RegistroRespuesta>();
        }
        catch (Exception)
        {
            // Algunos errores del servidor pueden no devolver un cuerpo JSON.
        }

        if (!response.IsSuccessStatusCode)
        {
            var mensaje = string.IsNullOrWhiteSpace(resultado?.Mensaje)
                ? "No se pudo completar el registro."
                : resultado!.Mensaje!;

            if (resultado?.Errores is { Count: > 0 })
            {
                mensaje += " " + string.Join(" ", resultado.Errores);
            }

            return (false, mensaje);
        }

        return (
            true,
            string.IsNullOrWhiteSpace(resultado?.Mensaje)
                ? "Cuenta creada correctamente."
                : resultado!.Mensaje!);
    }

    // Cerrar sesión
    public async Task LogoutAsync()
    {
        await _authenticationStateProvider
            .CerrarSesionAsync();
    }

    // Lee el mensaje que envía la API cuando la petición no fue exitosa.
    // Si la respuesta no trae un mensaje o no es JSON, usa el texto por defecto.
    private static async Task<string> LeerMensajeErrorAsync(
        HttpResponseMessage response,
        string mensajePorDefecto)
    {
        try
        {
            var respuesta = await response.Content
                .ReadFromJsonAsync<LoginResponseDto>();

            if (!string.IsNullOrWhiteSpace(respuesta?.Mensaje))
            {
                return respuesta.Mensaje;
            }
        }
        catch (Exception)
        {
            // La API puede responder con un cuerpo que no sea JSON.
        }

        return mensajePorDefecto;
    }

    private sealed class RegistroRespuesta
    {
        public string? Mensaje { get; set; }

        public List<string>? Errores { get; set; }
    }
}

