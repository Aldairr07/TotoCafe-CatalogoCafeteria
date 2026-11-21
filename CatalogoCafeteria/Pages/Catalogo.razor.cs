using CatalogoCafeteria.Helpers;
using CatalogoCafeteria.Models;
using CatalogoCafeteria.Services;
using CatalogoCafeteria.Shared.DTOs;
using Microsoft.AspNetCore.Components;
using System.Globalization;

namespace CatalogoCafeteria.Pages
{
    public partial class Catalogo : ComponentBase
    {
        [Inject]
        protected CatalogoService CatalogoService { get; set; } = default!;

        [Inject]
        protected MenuDiarioApiService MenuDiarioService { get; set; } = default!;

        [Inject]
        protected NavigationManager Navigation { get; set; } = default!;

        protected List<ProductoCatalogoItem> Productos { get; set; } = new();

        protected List<CategoriaDto> Categorias { get; set; } = new();

        protected int? CategoriaSeleccionada { get; set; }

        protected bool SoloMenuDelDia { get; set; }

        protected DateOnly FechaMenu { get; set; } = DateOnly.FromDateTime(DateTime.Today);

        protected string FechaMenuTexto => FechaMenu.ToString("yyyy-MM-dd");

        protected string FechaMenuLegible
        {
            get
            {
                var texto = FechaMenu.ToString(
                    "dddd, d 'de' MMMM 'de' yyyy",
                    CultureInfo.GetCultureInfo("es-MX"));

                return string.Concat(
                    texto[..1].ToUpperInvariant(),
                    texto[1..]);
            }
        }

        protected int CantidadPlatillosMenu =>
            MenuDelDiaActual?.Detalles.Count(d => d.Disponible) ?? 0;

        protected MenuDiarioDto? MenuDelDiaActual { get; set; }

        protected bool CargandoMenuDia { get; set; }

        protected string? MensajeMenuDia { get; set; }

        protected bool Cargando { get; set; } = true;

        protected string? MensajeError { get; set; }

        protected List<ProductoCatalogoItem> ProductosBaseMostrados
        {
            get
            {
                if (!SoloMenuDelDia)
                {
                    return Productos;
                }

                if (MenuDelDiaActual?.Detalles == null || MenuDelDiaActual.Detalles.Count == 0)
                {
                    return new List<ProductoCatalogoItem>();
                }

                return MenuDelDiaActual.Detalles
                    .Where(d => d.Disponible && d.Producto != null)
                    .Select(ProductoCatalogoItem.DesdeDetalleMenu)
                    .ToList();
            }
        }

        protected List<CategoriaDto> CategoriasMostradas
        {
            get
            {
                if (!SoloMenuDelDia || MenuDelDiaActual == null)
                {
                    return Categorias;
                }

                var ids = ProductosBaseMostrados
                    .Select(p => p.IdCategoria)
                    .Distinct()
                    .ToHashSet();

                return Categorias.Where(c => ids.Contains(c.IdCategoria)).ToList();
            }
        }

        protected List<ProductoCatalogoItem> ProductosFiltrados
        {
            get
            {
                var lista = ProductosBaseMostrados;

                if (!CategoriaSeleccionada.HasValue)
                {
                    return lista;
                }

                return lista
                    .Where(p => p.IdCategoria == CategoriaSeleccionada.Value)
                    .ToList();
            }
        }

        protected override async Task OnInitializedAsync()
        {
            AplicarParametrosDeUrl();
            await CargarCatalogo();
        }

        protected async Task CargarCatalogo()
        {
            Cargando = true;
            MensajeError = null;

            try
            {
                var productosTask =
                    CatalogoService.ObtenerProductosAsync();

                var categoriasTask =
                    CatalogoService.ObtenerCategoriasAsync();

                var menuTask =
                    CargarMenuDelDiaAsync(FechaMenu);

                await Task.WhenAll(
                    productosTask,
                    categoriasTask,
                    menuTask);

                Productos = (await productosTask)
                    .Select(ProductoCatalogoItem.DesdeProducto)
                    .ToList();
                Categorias = await categoriasTask;

                CategoriaSeleccionada = null;
            }
            catch (HttpRequestException)
            {
                MensajeError =
                    "No fue posible comunicarse con el servidor. Inténtalo nuevamente.";
            }
            catch (Exception)
            {
                MensajeError =
                    "Ocurrió un error al cargar el catálogo.";
            }
            finally
            {
                Cargando = false;
            }
        }

        protected async Task CargarMenuDelDiaAsync(DateOnly fecha)
        {
            CargandoMenuDia = true;
            MensajeMenuDia = null;

            try
            {
                var resultado = await MenuDiarioService.ObtenerMenuPublicoPorFechaAsync(fecha);
                if (resultado.Exito && resultado.Menu != null)
                {
                    MenuDelDiaActual = resultado.Menu;
                }
                else
                {
                    MenuDelDiaActual = null;
                    MensajeMenuDia = resultado.Mensaje;
                }
            }
            catch (Exception)
            {
                MenuDelDiaActual = null;
                MensajeMenuDia = "No se pudo cargar el menú del día. Inténtalo nuevamente.";
            }
            finally
            {
                CargandoMenuDia = false;
            }
        }

        protected async Task CambiarVistaMenuAsync(bool soloMenuDia)
        {
            SoloMenuDelDia = soloMenuDia;
            CategoriaSeleccionada = null;

            if (SoloMenuDelDia && MenuDelDiaActual == null && !CargandoMenuDia)
            {
                await CargarMenuDelDiaAsync(FechaMenu);
            }
        }

        protected async Task AlCambiarFechaMenuAsync(ChangeEventArgs e)
        {
            if (DateOnly.TryParse(e.Value?.ToString(), out var nuevaFecha))
            {
                FechaMenu = nuevaFecha;
                CategoriaSeleccionada = null;
                await CargarMenuDelDiaAsync(FechaMenu);
            }
        }

        protected void SeleccionarCategoria(int? categoriaId)
        {
            CategoriaSeleccionada = categoriaId;
        }

        protected string ObtenerClaseBotonCategoria(int? categoriaId)
        {
            return CategoriaSeleccionada == categoriaId
                ? "btn btn-primary"
                : "btn btn-outline-primary";
        }

        protected string UrlDetalleProducto(int idProducto)
        {
            return SoloMenuDelDia
                ? $"/producto/{idProducto}?vista=menu&fecha={FechaMenuTexto}"
                : $"/producto/{idProducto}";
        }

        private void AplicarParametrosDeUrl()
        {
            var parametros = ParametrosUrl.Leer(Navigation.Uri);

            if (parametros.TryGetValue("vista", out var vista) &&
                vista.ToString().Equals("menu", StringComparison.OrdinalIgnoreCase))
            {
                SoloMenuDelDia = true;
            }

            if (parametros.TryGetValue("fecha", out var fecha) &&
                DateOnly.TryParse(fecha.ToString(), out var fechaMenu))
            {
                FechaMenu = fechaMenu;
            }
        }

        protected static string DescripcionCorta(string? descripcion)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
            {
                return "Sin descripción disponible.";
            }

            var texto = descripcion.Trim();

            const int longitudMaxima = 100;

            return texto.Length <= longitudMaxima
                ? texto
                : $"{texto[..longitudMaxima].TrimEnd()}...";
        }

        protected static string FormatearPrecio(decimal precio)
        {
            return precio.ToString(
                "C",
                CultureInfo.GetCultureInfo("es-MX"));
        }
    }
}
