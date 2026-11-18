using CatalogoCafeteria;
using CatalogoCafeteria.Authentication;
using CatalogoCafeteria.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// URL base del API: cuando la app se abre en el mismo equipo usa el API local
// de siempre; cuando se abre desde otro dispositivo (p. ej. el celular en la
// misma red), usa la IP con la que se cargó la página en el puerto HTTP del API.
// Se puede sobrescribir con "Api:BaseUrl" en wwwroot/appsettings.json.
Uri apiBaseAddress;
var apiConfigurada = builder.Configuration["Api:BaseUrl"];

if (!string.IsNullOrWhiteSpace(apiConfigurada))
{
    apiBaseAddress = new Uri(apiConfigurada);
}
else
{
    var hostPagina = new Uri(builder.HostEnvironment.BaseAddress).Host;

    apiBaseAddress = hostPagina is "localhost" or "127.0.0.1"
        ? new Uri("https://localhost:7265/")
        : new Uri($"http://{hostPagina}:5033/");
}

// HttpClient para comunicarse con CatalogoCafeteria.Api
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = apiBaseAddress
});

// Autorización de Blazor WebAssembly
builder.Services.AddAuthorizationCore();

// Estado de autenticación mediante JWT
builder.Services.AddScoped<JwtAuthenticationStateProvider>();

builder.Services.AddScoped<AuthenticationStateProvider>(
    provider => provider.GetRequiredService<JwtAuthenticationStateProvider>());

// Servicios de autenticación
builder.Services.AddScoped<AuthService>();

// Servicios relacionados con productos
builder.Services.AddScoped<ProductoApiService>();

// Servicio HTTP para la administración de categorías
builder.Services.AddScoped<CategoriaApiService>();

// Servicio HTTP para administración y consulta del menú diario
builder.Services.AddScoped<MenuDiarioApiService>();

// Servicio para el catálogo público
builder.Services.AddScoped<CatalogoService>();

// Servicio del tema claro/oscuro
builder.Services.AddScoped<ThemeService>();

await builder.Build().RunAsync();
