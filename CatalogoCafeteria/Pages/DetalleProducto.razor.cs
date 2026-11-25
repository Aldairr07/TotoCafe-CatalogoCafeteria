using CatalogoCafeteria.Services;
using CatalogoCafeteria.Shared.DTOs;
using Microsoft.AspNetCore.Components;
using System.Globalization;

namespace CatalogoCafeteria.Pages
{
    public partial class DetalleProducto : ComponentBase
    {
        [Parameter]
        public int Id { get; set; }

        [SupplyParameterFromQuery(Name = "categoria")]
        public string? Categoria { get; set; }

        [SupplyParameterFromQuery(Name = "buscar")]
        public string? Buscar { get; set; }

        [SupplyParameterFromQuery(Name = "vista")]
        public string? Vista { get; set; }

        [SupplyParameterFromQuery(Name = "fecha")]
        public string? Fecha { get; set; }

        [Inject]
        protected CatalogoService CatalogoService { get; set; } = default!;

        protected ProductoDto? Producto { get; set; }

        protected bool Cargando { get; set; } = true;

        protected string? MensajeError { get; set; }

        protected bool ProductoNoDisponible { get; set; }

        protected string UrlCatalogo => CatalogoRutas.ConstruirCatalogo(
            CatalogoRutas.ObtenerCategoria(Categoria),
            Buscar,
            string.Equals(Vista, "menu", StringComparison.OrdinalIgnoreCase),
            CatalogoRutas.ObtenerFecha(Fecha));

        protected override async Task OnParametersSetAsync()
        {
            await CargarProducto();
        }

        protected async Task CargarProducto()
        {
            Cargando = true;
            MensajeError = null;
            Producto = null;
            ProductoNoDisponible = false;

            try
            {
                Producto = await CatalogoService
                    .ObtenerProductoPorIdAsync(Id);

                if (Producto == null)
                {
                    ProductoNoDisponible = true;
                }
            }
            catch (HttpRequestException)
            {
                MensajeError =
                    "No fue posible comunicarse con el servidor. Inténtalo nuevamente.";
            }
            catch (Exception)
            {
                MensajeError =
                    "Ocurrió un error al consultar el producto.";
            }
            finally
            {
                Cargando = false;
            }
        }

        protected static string FormatearPrecio(decimal precio)
        {
            return precio.ToString(
                "C",
                CultureInfo.GetCultureInfo("es-MX"));
        }
    }
}
