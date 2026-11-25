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

        [Inject]
        protected MenuDiarioApiService MenuDiarioService { get; set; } = default!;

        protected ProductoDto? Producto { get; set; }

        protected decimal PrecioOriginal { get; set; }

        protected decimal PrecioActual { get; set; }

        protected bool EsPrecioEspecial => PrecioOriginal != PrecioActual;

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
            PrecioOriginal = 0;
            PrecioActual = 0;

            try
            {
                var vistaMenu = string.Equals(Vista, "menu", StringComparison.OrdinalIgnoreCase);
                var fechaMenu = CatalogoRutas.ObtenerFecha(Fecha);

                Producto = await CatalogoService
                    .ObtenerProductoPorIdAsync(Id);

                if (Producto == null)
                {
                    ProductoNoDisponible = true;
                }
                else
                {
                    PrecioOriginal = Producto.Precio;
                    PrecioActual = Producto.Precio;

                    if (vistaMenu)
                    {
                        await AplicarPrecioDelMenuAsync(fechaMenu);
                    }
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

        private async Task AplicarPrecioDelMenuAsync(DateOnly fecha)
        {
            try
            {
                var resultado = await MenuDiarioService.ObtenerMenuPublicoPorFechaAsync(fecha);

                if (!resultado.Exito || resultado.Menu == null)
                {
                    return;
                }

                var detalle = resultado.Menu.Detalles
                    .FirstOrDefault(d => d.IdProducto == Id && d.Disponible);

                if (detalle?.PrecioEspecial.HasValue == true)
                {
                    PrecioActual = detalle.PrecioEspecial.Value;
                }
            }
            catch (Exception)
            {
                // Si falla la consulta del menú se conserva el precio habitual.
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
