using CatalogoCafeteria;
using CatalogoCafeteria.Authentication;
using CatalogoCafeteria.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// HttpClient para comunicarse con CatalogoCafeteria.Api
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7265/")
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

// Servicio para el catálogo público
builder.Services.AddScoped<CatalogoService>();

await builder.Build().RunAsync();