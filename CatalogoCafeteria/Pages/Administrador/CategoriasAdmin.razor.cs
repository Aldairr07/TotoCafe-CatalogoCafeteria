using CatalogoCafeteria.Services;
using CatalogoCafeteria.Shared.DTOs;
using Microsoft.AspNetCore.Components;

namespace CatalogoCafeteria.Pages.Administrador;

public partial class CategoriasAdmin : ComponentBase
{
    [Inject]
    protected CategoriaApiService CategoriaService { get; set; } = default!;

    protected List<CategoriaDto> Categorias { get; set; } = new();

    protected bool Cargando { get; set; }

    protected bool Guardando { get; set; }

    protected bool Desactivando { get; set; }

    protected string? MensajeAlerta { get; set; }

    protected bool OperacionExitosa { get; set; }

    protected string TextoBusqueda { get; set; } = string.Empty;

    protected string FiltroEstado { get; set; } = "todos";

    protected bool MostrarFormulario { get; set; }

    protected int? IdCategoriaEnEdicion { get; set; }

    protected CategoriaDto CategoriaForm { get; set; } = new() { Activo = true };

    protected CategoriaDto? CategoriaEnEdicion { get; set; }

    protected CategoriaDto? CategoriaPorDesactivar { get; set; }

    protected bool EsModoEdicion => IdCategoriaEnEdicion.HasValue;

    protected IEnumerable<CategoriaDto> CategoriasFiltradas =>
        Categorias.Where(c =>
            (FiltroEstado == "todos" ||
             (FiltroEstado == "activas" && c.Activo) ||
             (FiltroEstado == "inactivas" && !c.Activo)) &&
            (string.IsNullOrWhiteSpace(TextoBusqueda) ||
             c.Nombre.Contains(TextoBusqueda, StringComparison.OrdinalIgnoreCase) ||
             (c.Descripcion != null &&
              c.Descripcion.Contains(TextoBusqueda, StringComparison.OrdinalIgnoreCase))));

    protected override async Task OnInitializedAsync()
    {
        await CargarCategoriasAsync();
    }

    protected async Task CargarCategoriasAsync()
    {
        Cargando = true;

        try
        {
            var resultado = await CategoriaService.ObtenerCategoriasAdminAsync();

            if (resultado.Exito)
            {
                Categorias = resultado.Categorias;

                // Si la categoría que se estaba editando ya no existe, cerramos el formulario.
                if (IdCategoriaEnEdicion.HasValue &&
                    !Categorias.Any(c => c.IdCategoria == IdCategoriaEnEdicion.Value))
                {
                    CerrarFormulario();
                }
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
        IdCategoriaEnEdicion = null;
        CategoriaEnEdicion = null;
        CategoriaForm = new CategoriaDto
        {
            Activo = true,
            Orden = SugerirSiguienteOrden()
        };
        MostrarFormulario = true;
        LimpiarAlerta();
    }

    protected void SeleccionarParaEditar(CategoriaDto categoria)
    {
        IdCategoriaEnEdicion = categoria.IdCategoria;
        CategoriaEnEdicion = categoria;
        CategoriaForm = new CategoriaDto
        {
            IdCategoria = categoria.IdCategoria,
            Nombre = categoria.Nombre,
            Descripcion = categoria.Descripcion,
            Activo = categoria.Activo,
            Orden = categoria.Orden
        };
        MostrarFormulario = true;
        LimpiarAlerta();
    }

    protected void CerrarFormulario()
    {
        MostrarFormulario = false;
        IdCategoriaEnEdicion = null;
        CategoriaEnEdicion = null;
        CategoriaForm = new CategoriaDto { Activo = true };
    }

    protected async Task GuardarCategoriaAsync()
    {
        if (Guardando)
            return;

        Guardando = true;
        LimpiarAlerta();

        try
        {
            if (EsModoEdicion)
            {
                var id = IdCategoriaEnEdicion!.Value;
                var resultado = await CategoriaService.ActualizarCategoriaAsync(id, CategoriaForm);

                OperacionExitosa = resultado.Exito;
                MensajeAlerta = resultado.Mensaje;

                if (resultado.Exito)
                {
                    CerrarFormulario();
                    await CargarCategoriasAsync();
                }
            }
            else
            {
                CategoriaForm.Activo = true;

                var resultado = await CategoriaService.CrearCategoriaAsync(CategoriaForm);

                OperacionExitosa = resultado.Exito;
                MensajeAlerta = resultado.Mensaje;

                if (resultado.Exito)
                {
                    CerrarFormulario();
                    await CargarCategoriasAsync();
                }
            }
        }
        finally
        {
            Guardando = false;
        }
    }

    protected void SolicitarConfirmacionDesactivar(CategoriaDto categoria)
    {
        CategoriaPorDesactivar = categoria;
        LimpiarAlerta();
    }

    protected void CancelarDesactivacion()
    {
        if (Desactivando)
            return;

        CategoriaPorDesactivar = null;
    }

    protected async Task ConfirmarDesactivacionAsync()
    {
        if (CategoriaPorDesactivar == null || Desactivando)
            return;

        Desactivando = true;

        try
        {
            var id = CategoriaPorDesactivar.IdCategoria;
            var resultado = await CategoriaService.DesactivarCategoriaAsync(id);

            OperacionExitosa = resultado.Exito;
            MensajeAlerta = resultado.Mensaje;

            if (resultado.Exito && IdCategoriaEnEdicion == id)
            {
                CerrarFormulario();
            }

            CategoriaPorDesactivar = null;

            if (resultado.Exito)
            {
                await CargarCategoriasAsync();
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

    private int SugerirSiguienteOrden()
    {
        if (!Categorias.Any())
            return 1;

        var siguiente = Categorias.Max(c => c.Orden) + 1;
        return siguiente > 9999 ? 9999 : siguiente;
    }
}
