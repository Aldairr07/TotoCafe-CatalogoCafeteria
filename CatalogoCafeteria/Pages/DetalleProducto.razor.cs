using CatalogoCafeteria.Models;
using CatalogoCafeteria.Services;
using Microsoft.AspNetCore.Components;
using System.Globalization;

namespace CatalogoCafeteria.Pages
{
    public partial class DetalleProducto : ComponentBase
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        protected ProductoApiService ProductoService { get; set; } = default!;

        protected ProductoCatalogo? Producto { get; set; }

        protected bool Cargando { get; set; } = true;

        protected string? MensajeError { get; set; }

        protected override async Task OnParametersSetAsync()
        {
            await CargarProducto();
        }

        protected async Task CargarProducto()
        {
            Cargando = true;
            MensajeError = null;
            Producto = null;

            var resultado = await ProductoService
                .ObtenerProductoPublicoPorIdAsync(Id);

            Cargando = false;

            if (!resultado.Exito)
            {
                MensajeError = resultado.Mensaje;
                return;
            }

            Producto = resultado.Producto;
        }

        protected static string FormatearPrecio(decimal precio)
        {
            return precio.ToString("C", CultureInfo.GetCultureInfo("es-MX"));
        }
    }
}
