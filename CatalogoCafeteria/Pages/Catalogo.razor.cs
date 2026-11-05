using CatalogoCafeteria.Models;
using CatalogoCafeteria.Services;
using Microsoft.AspNetCore.Components;
using System.Globalization;

namespace CatalogoCafeteria.Pages
{
    public partial class Catalogo : ComponentBase
    {
        [Inject]
        protected ProductoApiService ProductoService { get; set; } = default!;

        protected List<ProductoCatalogo> Productos { get; set; } = new();

        protected bool Cargando { get; set; } = true;

        protected string? MensajeError { get; set; }

        protected override async Task OnInitializedAsync()
        {
            await CargarProductos();
        }

        protected async Task CargarProductos()
        {
            Cargando = true;
            MensajeError = null;

            var resultado = await ProductoService.ObtenerProductosAsync();

            Cargando = false;

            if (!resultado.Exito)
            {
                MensajeError = resultado.Mensaje;
                return;
            }

            Productos = resultado.Productos;
        }

        protected static string DescripcionCorta(string? descripcion)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
            {
                return "Sin descripción.";
            }

            var texto = descripcion.Trim();

            return texto.Length <= 110
                ? texto
                : $"{texto[..110].TrimEnd()}...";
        }

        protected static string FormatearPrecio(decimal precio)
        {
            return precio.ToString("C", CultureInfo.GetCultureInfo("es-MX"));
        }
    }
}
