
using CatalogoCafeteria.Authentication;
using CatalogoCafeteria.Models;
using System.Net.Http.Json;

namespace CatalogoCafeteria.Services;

public class AuthService
{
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
        var response = await _httpClient.PostAsJsonAsync(
            "api/Auth/login",
            login);

        if (!response.IsSuccessStatusCode)
        {
            return (
                false,
                "Correo o contraseña incorrectos.");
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

        var response = await _httpClient.PostAsJsonAsync(
            "api/Auth/google",
            new { Credential = credential });

        if (!response.IsSuccessStatusCode)
        {
            return (
                false,
                "No se pudo iniciar sesión con Google. "
                + "Verifica tu cuenta y la configuración del servidor.");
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

    // Cerrar sesión
    public async Task LogoutAsync()
    {
        await _authenticationStateProvider
            .CerrarSesionAsync();
    }
}

