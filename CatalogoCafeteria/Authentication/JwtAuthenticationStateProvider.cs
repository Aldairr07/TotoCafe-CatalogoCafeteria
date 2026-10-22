using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;

namespace CatalogoCafeteria.Authentication;

public class JwtAuthenticationStateProvider : AuthenticationStateProvider
{
    private readonly IJSRuntime _jsRuntime;
    private readonly HttpClient _httpClient;

    private const string TokenKey = "authToken";

    private static readonly ClaimsPrincipal UsuarioAnonimo =
        new(new ClaimsIdentity());

    public JwtAuthenticationStateProvider(
        IJSRuntime jsRuntime,
        HttpClient httpClient)
    {
        _jsRuntime = jsRuntime;
        _httpClient = httpClient;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await _jsRuntime.InvokeAsync<string?>(
            "localStorage.getItem",
            TokenKey);

        if (string.IsNullOrWhiteSpace(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = null;

            return new AuthenticationState(UsuarioAnonimo);
        }

        var usuario = ObtenerUsuarioDesdeToken(token);

        if (usuario == null)
        {
            await _jsRuntime.InvokeVoidAsync(
                "localStorage.removeItem",
                TokenKey);

            _httpClient.DefaultRequestHeaders.Authorization = null;

            return new AuthenticationState(UsuarioAnonimo);
        }

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                token);

        return new AuthenticationState(usuario);
    }

    public async Task MarcarUsuarioAutenticadoAsync(string token)
    {
        await _jsRuntime.InvokeVoidAsync(
            "localStorage.setItem",
            TokenKey,
            token);

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                token);

        var usuario =
            ObtenerUsuarioDesdeToken(token)
            ?? UsuarioAnonimo;

        NotifyAuthenticationStateChanged(
            Task.FromResult(
                new AuthenticationState(usuario)));
    }

    public async Task CerrarSesionAsync()
    {
        await _jsRuntime.InvokeVoidAsync(
            "localStorage.removeItem",
            TokenKey);

        _httpClient.DefaultRequestHeaders.Authorization = null;

        NotifyAuthenticationStateChanged(
            Task.FromResult(
                new AuthenticationState(
                    UsuarioAnonimo)));
    }

    private ClaimsPrincipal? ObtenerUsuarioDesdeToken(string token)
    {
        try
        {
            var partes = token.Split('.');

            if (partes.Length != 3)
            {
                return null;
            }

            var payloadBytes =
                ParseBase64WithoutPadding(partes[1]);

            var payload =
                JsonSerializer.Deserialize<
                    Dictionary<string, JsonElement>>(
                    payloadBytes);

            if (payload == null)
            {
                return null;
            }

            if (payload.TryGetValue(
                    "exp",
                    out var expElement))
            {
                var exp = expElement.GetInt64();

                var expiracion =
                    DateTimeOffset.FromUnixTimeSeconds(exp);

                if (expiracion <= DateTimeOffset.UtcNow)
                {
                    return null;
                }
            }

            var claims = new List<Claim>();

            foreach (var item in payload)
            {
                var nombre = item.Key;

                if (nombre == "role" ||
                    nombre.EndsWith("/role"))
                {
                    if (item.Value.ValueKind ==
                        JsonValueKind.Array)
                    {
                        foreach (var rol in
                                 item.Value.EnumerateArray())
                        {
                            claims.Add(
                                new Claim(
                                    ClaimTypes.Role,
                                    rol.GetString()
                                    ?? string.Empty));
                        }
                    }
                    else
                    {
                        claims.Add(
                            new Claim(
                                ClaimTypes.Role,
                                item.Value.GetString()
                                ?? string.Empty));
                    }

                    continue;
                }

                if (nombre == "email" ||
                    nombre.EndsWith("/emailaddress"))
                {
                    claims.Add(
                        new Claim(
                            ClaimTypes.Email,
                            item.Value.GetString()
                            ?? string.Empty));

                    continue;
                }

                if (nombre == "sub" ||
                    nombre.EndsWith("/nameidentifier"))
                {
                    claims.Add(
                        new Claim(
                            ClaimTypes.NameIdentifier,
                            item.Value.GetString()
                            ?? string.Empty));

                    continue;
                }

                if (item.Value.ValueKind ==
                    JsonValueKind.String)
                {
                    claims.Add(
                        new Claim(
                            nombre,
                            item.Value.GetString()
                            ?? string.Empty));
                }
            }

            var identity =
                new ClaimsIdentity(
                    claims,
                    "jwt",
                    ClaimTypes.Email,
                    ClaimTypes.Role);

            return new ClaimsPrincipal(identity);
        }
        catch
        {
            return null;
        }
    }

    private static byte[] ParseBase64WithoutPadding(
        string base64)
    {
        base64 = base64
            .Replace('-', '+')
            .Replace('_', '/');

        switch (base64.Length % 4)
        {
            case 2:
                base64 += "==";
                break;

            case 3:
                base64 += "=";
                break;
        }

        return Convert.FromBase64String(base64);
    }
}