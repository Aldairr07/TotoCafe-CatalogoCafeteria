using CatalogoCafeteria.Helpers;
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

        [Inject]
        protected CatalogoService CatalogoService { get; set; } = default!;

        [Inject]
        protected MenuDiarioApiService MenuDiarioService { get; set; } = default!;

        [Inject]
        protected NavigationManager Navigation { get; set; } = default!;

        protected ProductoDto? Producto { get; set; }

        protected decimal PrecioOriginal { get; set; }

        protected decimal PrecioActual { get; set; }

        protected bool EsPrecioEspecial => PrecioOriginal != PrecioActual;

        protected string UrlVolverCatalogo { get; set; } = "/catalogo";

        protected bool Cargando { get; set; } = true;

        protected string? MensajeError { get; set; }

        protected bool ProductoNoDisponible { get; set; }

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
            UrlVolverCatalogo = "/catalogo";

            try
            {
                var (vistaMenu, fechaMenu) = LeerContextoMenu();

                if (vistaMenu)
                {
                    UrlVolverCatalogo = $"/catalogo?vista=menu&fecha={fechaMenu:yyyy-MM-dd}";
                }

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

        private (bool VistaMenu, DateOnly Fecha) LeerContextoMenu()
        {
            var parametros = ParametrosUrl.Leer(Navigation.Uri);

            var vistaMenu = parametros.TryGetValue("vista", out var vista) &&
                vista.ToString().Equals("menu", StringComparison.OrdinalIgnoreCase);

            var fecha = DateOnly.FromDateTime(DateTime.Today);
            if (parametros.TryGetValue("fecha", out var fechaTexto) &&
                DateOnly.TryParse(fechaTexto.ToString(), out var fechaParseada))
            {
                fecha = fechaParseada;
            }

            return (vistaMenu, fecha);
        }

        protected static string FormatearPrecio(decimal precio)
        {
            return precio.ToString(
                "C",
                CultureInfo.GetCultureInfo("es-MX"));
        }
    }
}
