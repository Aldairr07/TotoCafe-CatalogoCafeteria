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

        protected List<ProductoDto> Productos { get; set; } = new();

        protected List<CategoriaDto> Categorias { get; set; } = new();

        protected int? CategoriaSeleccionada { get; set; }

        protected bool Cargando { get; set; } = true;

        protected string? MensajeError { get; set; }

        protected List<ProductoDto> ProductosFiltrados
        {
            get
            {
                if (!CategoriaSeleccionada.HasValue)
                {
                    return Productos;
                }

                return Productos
                    .Where(p => p.IdCategoria == CategoriaSeleccionada.Value)
                    .ToList();
            }
        }

        protected override async Task OnInitializedAsync()
        {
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

                await Task.WhenAll(
                    productosTask,
                    categoriasTask);

                Productos = await productosTask;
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