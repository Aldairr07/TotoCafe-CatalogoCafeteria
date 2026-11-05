using CatalogoCafeteria.Services;
using CatalogoCafeteria.Shared.DTOs;
using Microsoft.AspNetCore.Components;

namespace CatalogoCafeteria.Pages.Administrador
{
    public partial class ProductosAdmin : ComponentBase
    {
        [Inject]
        protected ProductoApiService ProductoService { get; set; } = default!;

        protected List<ProductoDto> Productos { get; set; } = new();

        protected bool Cargando { get; set; }

        protected bool Desactivando { get; set; }

        protected string? MensajeAlerta { get; set; }

        protected bool OperacionExitosa { get; set; }

        protected string TextoBusqueda { get; set; } = string.Empty;

        protected string FiltroEstado { get; set; } = "todos";

        protected bool MostrarFormulario { get; set; }

        protected int? IdProductoEnEdicion { get; set; }

        protected ProductoDto? ProductoEnEdicion { get; set; }

        protected ProductoDto? ProductoPorDesactivar { get; set; }

        protected IEnumerable<ProductoDto> ProductosFiltrados =>
            Productos.Where(p =>
                (FiltroEstado == "todos" ||
                 (FiltroEstado == "activos" && p.Activo) ||
                 (FiltroEstado == "inactivos" && !p.Activo)) &&
                (string.IsNullOrWhiteSpace(TextoBusqueda) ||
                 p.Nombre.Contains(TextoBusqueda, StringComparison.OrdinalIgnoreCase) ||
                 (p.Descripcion != null && p.Descripcion.Contains(TextoBusqueda, StringComparison.OrdinalIgnoreCase)) ||
                 (p.Categoria?.Nombre != null && p.Categoria.Nombre.Contains(TextoBusqueda, StringComparison.OrdinalIgnoreCase))));

        protected override async Task OnInitializedAsync()
        {
            await CargarProductosAsync();
        }

        protected async Task CargarProductosAsync()
        {
            Cargando = true;

            try
            {
                var resultado = await ProductoService.ObtenerProductosAdminAsync();

                if (resultado.Exito)
                {
                    Productos = resultado.Productos;
                }
                else
                {
                    OperacionExitosa = false;
                    MensajeAlerta = resultado.Mensaje;
                }
            }
            finally
            {
                Cargando = false;
            }
        }

        protected void AbrirFormularioNuevo()
        {
            IdProductoEnEdicion = null;
            ProductoEnEdicion = null;
            MostrarFormulario = true;
            LimpiarAlerta();
        }

        protected void SeleccionarParaEditar(ProductoDto producto)
        {
            IdProductoEnEdicion = producto.IdProducto;
            ProductoEnEdicion = producto;
            MostrarFormulario = true;
            LimpiarAlerta();
        }

        protected void CerrarFormulario()
        {
            MostrarFormulario = false;
            IdProductoEnEdicion = null;
            ProductoEnEdicion = null;
        }

        protected async Task AlGuardarProductoAsync(string mensajeExito)
        {
            MostrarFormulario = false;
            IdProductoEnEdicion = null;
            ProductoEnEdicion = null;

            OperacionExitosa = true;
            MensajeAlerta = mensajeExito;

            await CargarProductosAsync();
        }

        protected void SolicitarConfirmacionDesactivar(ProductoDto producto)
        {
            ProductoPorDesactivar = producto;
            LimpiarAlerta();
        }

        protected void CancelarDesactivacion()
        {
            if (Desactivando)
                return;

            ProductoPorDesactivar = null;
        }

        protected async Task ConfirmarDesactivacionAsync()
        {
            if (ProductoPorDesactivar == null || Desactivando)
                return;

            Desactivando = true;

            try
            {
                var id = ProductoPorDesactivar.IdProducto;
                var resultado = await ProductoService.DesactivarProductoAsync(id);

                OperacionExitosa = resultado.Exito;
                MensajeAlerta = resultado.Mensaje;

                if (resultado.Exito && IdProductoEnEdicion == id)
                {
                    CerrarFormulario();
                }

                ProductoPorDesactivar = null;

                if (resultado.Exito)
                {
                    await CargarProductosAsync();
                }
            }
            finally
            {
                Desactivando = false;
            }
        }

        protected void LimpiarAlerta()
        {
            MensajeAlerta = null;
        }
    }
}

