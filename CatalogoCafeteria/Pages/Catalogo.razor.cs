using CatalogoCafeteria.Models;
using CatalogoCafeteria.Services;
using CatalogoCafeteria.Shared.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using System.Globalization;
using System.Text;

namespace CatalogoCafeteria.Pages
{
    public partial class Catalogo : ComponentBase, IDisposable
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

        protected string TextoBusqueda { get; set; } = string.Empty;

        protected bool SoloMenuDelDia { get; set; }

        protected DateOnly FechaMenu { get; set; } = DateOnly.FromDateTime(DateTime.Today);

        protected string FechaMenuTexto => FechaMenu.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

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

        protected bool HayFiltrosActivos =>
            CategoriaSeleccionada.HasValue ||
            !string.IsNullOrWhiteSpace(TextoBusqueda) ||
            SoloMenuDelDia ||
            FechaMenu != DateOnly.FromDateTime(DateTime.Today);

        protected string TextoResultados
        {
            get
            {
                var cantidad = ProductosFiltrados.Count;
                var etiqueta = cantidad == 1 ? "producto" : "productos";

                return SoloMenuDelDia
                    ? $"Menú del {FechaMenu:dd/MM/yyyy}: {cantidad} {etiqueta}"
                    : $"{cantidad} {etiqueta}";
            }
        }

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
                var texto = TextoBusqueda.Trim();

                if (!CategoriaSeleccionada.HasValue && texto.Length == 0)
                {
                    return lista;
                }

                return lista
                    .Where(p => (!CategoriaSeleccionada.HasValue ||
                                 p.IdCategoria == CategoriaSeleccionada.Value) &&
                                (texto.Length == 0 || CoincideConBusqueda(p, texto)))
                    .ToList();
            }
        }

        protected override async Task OnInitializedAsync()
        {
            AplicarParametrosDeUrl(Navigation.Uri);
            Navigation.LocationChanged += AlCambiarUbicacion;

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

                if (CategoriaSeleccionada.HasValue &&
                    !Categorias.Any(c => c.IdCategoria == CategoriaSeleccionada.Value))
                {
                    CategoriaSeleccionada = null;
                    ActualizarUrl();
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
            catch (HttpRequestException)
            {
                MenuDelDiaActual = null;
                MensajeMenuDia = "No fue posible consultar el menú del día. Inténtalo nuevamente.";
            }
            catch (Exception)
            {
                MenuDelDiaActual = null;
                MensajeMenuDia = "Ocurrió un error al consultar el menú del día.";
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

            ActualizarUrl();
        }

        protected async Task AlCambiarFechaMenuAsync(ChangeEventArgs e)
        {
            if (DateOnly.TryParse(e.Value?.ToString(), out var nuevaFecha))
            {
                FechaMenu = nuevaFecha;
                CategoriaSeleccionada = null;
                await CargarMenuDelDiaAsync(FechaMenu);
                ActualizarUrl();
            }
        }

        protected void SeleccionarCategoria(int? categoriaId)
        {
            CategoriaSeleccionada = categoriaId;
            ActualizarUrl();
        }

        protected void AlCambiarBusqueda(ChangeEventArgs e)
        {
            TextoBusqueda = e.Value?.ToString() ?? string.Empty;
            ActualizarUrl();
        }

        protected void LimpiarBusqueda()
        {
            TextoBusqueda = string.Empty;
            ActualizarUrl();
        }

        protected void LimpiarFiltros()
        {
            CategoriaSeleccionada = null;
            TextoBusqueda = string.Empty;
            SoloMenuDelDia = false;
            FechaMenu = DateOnly.FromDateTime(DateTime.Today);
            ActualizarUrl();
        }

        protected int ContarProductos(int idCategoria)
        {
            return ProductosBaseMostrados.Count(p => p.IdCategoria == idCategoria);
        }

        protected string ObtenerClaseBotonCategoria(int? categoriaId)
        {
            return CategoriaSeleccionada == categoriaId
                ? "catalogo-chip activo"
                : "catalogo-chip";
        }

        protected string ObtenerUrlProducto(int idProducto)
        {
            return CatalogoRutas.ConstruirProducto(
                idProducto,
                CategoriaSeleccionada,
                TextoBusqueda,
                SoloMenuDelDia,
                FechaMenu);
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

        private static bool CoincideConBusqueda(ProductoCatalogoItem producto, string texto)
        {
            var busqueda = Normalizar(texto);

            return Normalizar(producto.Nombre).Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                   Normalizar(producto.Descripcion).Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                   Normalizar(producto.Categoria?.Nombre).Contains(busqueda, StringComparison.OrdinalIgnoreCase);
        }

        private static string Normalizar(string? valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                return string.Empty;
            }

            var descompuesto = valor.Normalize(NormalizationForm.FormD);

            return new string(descompuesto
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                .ToArray())
                .Normalize(NormalizationForm.FormC);
        }

        private void AplicarParametrosDeUrl(string uri)
        {
            var parametros = CatalogoRutas.LeerParametros(uri);

            CategoriaSeleccionada = CatalogoRutas.ObtenerCategoria(parametros.GetValueOrDefault("categoria"));
            TextoBusqueda = parametros.GetValueOrDefault("buscar") ?? string.Empty;
            SoloMenuDelDia = string.Equals(
                parametros.GetValueOrDefault("vista"),
                "menu",
                StringComparison.OrdinalIgnoreCase);
            FechaMenu = CatalogoRutas.ObtenerFecha(parametros.GetValueOrDefault("fecha"));
        }

        private void ActualizarUrl()
        {
            var destino = CatalogoRutas.ConstruirCatalogo(
                CategoriaSeleccionada,
                TextoBusqueda,
                SoloMenuDelDia,
                FechaMenu);

            var destinoAbsoluto = new Uri(new Uri(Navigation.BaseUri), destino).AbsoluteUri;

            if (!string.Equals(Navigation.Uri, destinoAbsoluto, StringComparison.Ordinal))
            {
                Navigation.NavigateTo(destino, replace: true);
            }
        }

        private async void AlCambiarUbicacion(object? sender, LocationChangedEventArgs e)
        {
            var fechaAnterior = FechaMenu;
            var vistaAnterior = SoloMenuDelDia;

            AplicarParametrosDeUrl(e.Location);

            if (Cargando)
            {
                return;
            }

            if (FechaMenu != fechaAnterior ||
                (SoloMenuDelDia && !vistaAnterior &&
                 MenuDelDiaActual == null && !CargandoMenuDia))
            {
                await CargarMenuDelDiaAsync(FechaMenu);
            }

            await InvokeAsync(StateHasChanged);
        }

        public void Dispose()
        {
            Navigation.LocationChanged -= AlCambiarUbicacion;
        }
    }
}
