using CatalogoCafeteria.Services;
using CatalogoCafeteria.Shared.DTOs;
using Microsoft.AspNetCore.Components;

namespace CatalogoCafeteria.Pages.Administrador;

public partial class MenuDiarioAdmin : ComponentBase
{
    [Inject]
    protected MenuDiarioApiService MenuDiarioService { get; set; } = default!;

    [Inject]
    protected ProductoApiService ProductoService { get; set; } = default!;

    [Inject]
    protected CatalogoService CatalogoService { get; set; } = default!;

    protected DateOnly FechaSeleccionada { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    protected string FechaInputTexto => FechaSeleccionada.ToString("yyyy-MM-dd");

    protected List<ProductoDto> ProductosActivos { get; set; } = new();

    protected List<ItemMenuSeleccionado> ProductosEnMenu { get; set; } = new();
    protected List<ItemMenuSeleccionado> ProductosInactivosEnMenu =>
        ProductosEnMenu.Where(p => !p.ProductoActivo).ToList();
    protected bool MenuActivo { get; set; } = true;

    protected bool ExisteMenuEnServidor { get; set; }

    protected string? CreadoPorNombre { get; set; }

    protected bool CargandoCatalogo { get; set; }

    protected bool CargandoMenuFecha { get; set; }

    protected bool Guardando { get; set; }

    protected string TextoBusqueda { get; set; } = string.Empty;

    protected string CategoriaSeleccionada { get; set; } = "todas";

    protected string VistaMovilActiva { get; set; } = "disponibles";

    protected string? MensajeAlerta { get; set; }

    protected string TipoAlerta { get; set; } = "info";

    protected List<string> ErroresValidacion { get; set; } = new();

    protected IEnumerable<string> CategoriasDisponibles =>
        ProductosActivos
            .Select(p => ObtenerNombreCategoria(p))
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c);

    protected IEnumerable<ProductoDto> ProductosActivosFiltrados =>
        ProductosActivos.Where(p =>
            (CategoriaSeleccionada == "todas" ||
             string.Equals(ObtenerNombreCategoria(p), CategoriaSeleccionada, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrWhiteSpace(TextoBusqueda) ||
             p.Nombre.Contains(TextoBusqueda, StringComparison.OrdinalIgnoreCase) ||
             (p.Descripcion != null && p.Descripcion.Contains(TextoBusqueda, StringComparison.OrdinalIgnoreCase)) ||
             ObtenerNombreCategoria(p).Contains(TextoBusqueda, StringComparison.OrdinalIgnoreCase)));

    protected override async Task OnInitializedAsync()
    {
        await CargarDatosInicialesAsync();
    }

    protected async Task CargarDatosInicialesAsync()
    {
        await CargarProductosActivosAsync();
        await CargarMenuDeFechaAsync(limpiarAlertas: false);
    }

    protected async Task CargarProductosActivosAsync()
    {
        CargandoCatalogo = true;

        try
        {
            // Primero consultamos el endpoint de productos públicos activos (que ya filtra producto activo y categoría activa)
            try
            {
                var productosPublicos = await CatalogoService.ObtenerProductosAsync();
                if (productosPublicos.Count > 0)
                {
                    ProductosActivos = productosPublicos
                        .Where(p => p.Activo)
                        .OrderBy(p => ObtenerNombreCategoria(p))
                        .ThenBy(p => p.Nombre)
                        .ToList();
                    return;
                }
            }
            catch
            {
                // Si falla, usamos el servicio administrativo como respaldo
            }

            var resultadoAdmin = await ProductoService.ObtenerProductosAdminAsync();

            if (resultadoAdmin.Exito)
            {
                ProductosActivos = resultadoAdmin.Productos
                    .Where(p => p.Activo)
                    .OrderBy(p => ObtenerNombreCategoria(p))
                    .ThenBy(p => p.Nombre)
                    .ToList();
            }
            else
            {
                MostrarMensaje(resultadoAdmin.Mensaje, "danger");
            }
        }
        finally
        {
            CargandoCatalogo = false;
        }
    }

    protected async Task AlCambiarFechaInput(ChangeEventArgs e)
    {
        var valor = e.Value?.ToString();

        if (DateOnly.TryParse(valor, out var nuevaFecha))
        {
            FechaSeleccionada = nuevaFecha;
            await CargarMenuDeFechaAsync(limpiarAlertas: true);
        }
        else
        {
            MostrarMensaje("Selecciona una fecha válida para consultar o configurar el menú.", "warning");
        }
    }

    protected async Task SeleccionarFechaRapidaAsync(DateOnly fecha)
    {
        if (CargandoMenuFecha || Guardando)
            return;

        FechaSeleccionada = fecha;
        await CargarMenuDeFechaAsync(limpiarAlertas: true);
    }

    protected Task CambiarDiaAsync(int dias)
    {
        return SeleccionarFechaRapidaAsync(FechaSeleccionada.AddDays(dias));
    }

    protected async Task CargarMenuDeFechaAsync(bool limpiarAlertas = true)
    {
        CargandoMenuFecha = true;
        ErroresValidacion.Clear();

        if (limpiarAlertas)
        {
            LimpiarAlerta();
        }

        try
        {
            var resultado = await MenuDiarioService.ObtenerMenuAdminPorFechaAsync(FechaSeleccionada);

            if (!resultado.Exito)
            {
                ExisteMenuEnServidor = false;
                CreadoPorNombre = null;
                MenuActivo = true;
                ProductosEnMenu.Clear();
                MostrarMensaje(resultado.Mensaje, "danger");
                return;
            }

            if (resultado.ExisteMenu && resultado.Menu != null)
            {
                AplicarMenuCargado(resultado.Menu);
            }
            else
            {
                ExisteMenuEnServidor = false;
                CreadoPorNombre = null;
                MenuActivo = true;
                ProductosEnMenu.Clear();
            }
        }
        finally
        {
            CargandoMenuFecha = false;
        }
    }

    private void AplicarMenuCargado(MenuDiarioDto menu)
    {
        ExisteMenuEnServidor = true;
        MenuActivo = menu.Activo;
        CreadoPorNombre = menu.CreadoPorNombre;

        var mapaProductos = ProductosActivos.ToDictionary(p => p.IdProducto);

        ProductosEnMenu = menu.Detalles
            .Select(d =>
            {
                mapaProductos.TryGetValue(d.IdProducto, out var prodActivo);
                var prodReferencia = d.Producto ?? prodActivo;

                var precioBase = prodReferencia?.Precio ?? d.PrecioEspecial ?? 0m;
                var precioDia = d.PrecioEspecial ?? precioBase;

                return new ItemMenuSeleccionado
                {
                    IdProducto = d.IdProducto,
                    Nombre = prodReferencia?.Nombre ?? $"Producto #{d.IdProducto}",
                    CategoriaNombre = prodReferencia?.Categoria?.Nombre
                        ?? (prodActivo != null ? ObtenerNombreCategoria(prodActivo) : "General"),
                    ImagenUrl = prodReferencia?.ImagenUrl,
                    PrecioCatalogo = precioBase,
                    PrecioDia = precioDia > 0 ? precioDia : precioBase,
                    Disponible = d.Disponible,
                    ProductoActivo = prodReferencia?.Activo ?? true && (prodReferencia?.Categoria?.Activo ?? true)
                };
            })
            .ToList();
    }

    protected bool EstaEnMenu(int idProducto) =>
        ProductosEnMenu.Any(p => p.IdProducto == idProducto);

    protected void AlternarProducto(ProductoDto producto)
    {
        ErroresValidacion.Clear();

        var existente = ProductosEnMenu.FirstOrDefault(p => p.IdProducto == producto.IdProducto);

        if (existente != null)
        {
            ProductosEnMenu.Remove(existente);
        }
        else
        {
            ProductosEnMenu.Add(new ItemMenuSeleccionado
            {
                IdProducto = producto.IdProducto,
                Nombre = producto.Nombre,
                CategoriaNombre = ObtenerNombreCategoria(producto),
                ImagenUrl = producto.ImagenUrl,
                PrecioCatalogo = producto.Precio,
                PrecioDia = producto.Precio,
                Disponible = true,
                ProductoActivo = producto.Activo
            });
        }
    }

    protected void QuitarProductoDelMenu(int idProducto)
    {
        ErroresValidacion.Clear();
        ProductosEnMenu.RemoveAll(p => p.IdProducto == idProducto);
    }

    protected void AgregarTodosFiltrados()
    {
        ErroresValidacion.Clear();

        foreach (var producto in ProductosActivosFiltrados)
        {
            if (!EstaEnMenu(producto.IdProducto))
            {
                ProductosEnMenu.Add(new ItemMenuSeleccionado
                {
                    IdProducto = producto.IdProducto,
                    Nombre = producto.Nombre,
                    CategoriaNombre = ObtenerNombreCategoria(producto),
                    ImagenUrl = producto.ImagenUrl,
                    PrecioCatalogo = producto.Precio,
                    PrecioDia = producto.Precio,
                    Disponible = true,
                    ProductoActivo = producto.Activo
                });
            }
        }
    }

    protected void VaciarSeleccion()
    {
        ErroresValidacion.Clear();
        ProductosEnMenu.Clear();
    }

    protected void RestaurarPrecioBase(ItemMenuSeleccionado item)
    {
        item.PrecioDia = item.PrecioCatalogo;
        ErroresValidacion.Clear();
    }

    protected bool ValidarConfiguracion()
    {
        ErroresValidacion.Clear();

        if (!ProductosEnMenu.Any(p => p.ProductoActivo))
        {
            ErroresValidacion.Add(ProductosEnMenu.Count == 0
                ? "Debes seleccionar al menos un producto activo para el menú del día."
                : "Todos los productos del menú están desactivados. Agrega al menos un producto activo.");
        }

        var idsRepetidos = ProductosEnMenu
            .GroupBy(p => p.IdProducto)
            .Where(g => g.Count() > 1)
            .Select(g => g.First().Nombre)
            .ToList();

        if (idsRepetidos.Count > 0)
        {
            ErroresValidacion.Add($"No se permiten productos duplicados en el menú: {string.Join(", ", idsRepetidos)}.");
        }

        foreach (var item in ProductosEnMenu)
        {
            if (item.PrecioDia < 0.01m || item.PrecioDia > 9999.99m)
            {
                ErroresValidacion.Add(
                    $"El precio del día para \"{item.Nombre}\" debe estar entre $0.01 y $9,999.99.");
            }
        }

        return ErroresValidacion.Count == 0;
    }

    protected async Task GuardarConfiguracionAsync()
    {
        if (Guardando)
            return;

        LimpiarAlerta();

        if (!ValidarConfiguracion())
        {
            MostrarMensaje("Revisa las validaciones pendientes antes de guardar el menú.", "warning");
            return;
        }

        Guardando = true;

        try
        {
            // Los productos desactivados no se envían: la API rechazaría todo el menú
            var quitados = ProductosInactivosEnMenu.Select(p => p.Nombre).ToList();

            var productosDto = ProductosEnMenu
                .Where(p => p.ProductoActivo)
                .Select(p => new MenuDiarioProductoDto
                {
                    IdProducto = p.IdProducto,
                    PrecioDia = Math.Round(p.PrecioDia, 2),
                    Disponible = p.Disponible
                })
                .ToList();

            if (ExisteMenuEnServidor)
            {
                var dtoActualizar = new ActualizarMenuDiarioDto
                {
                    Activo = MenuActivo,
                    Productos = productosDto
                };

                var resultado = await MenuDiarioService.ActualizarMenuDiarioAsync(
                    FechaSeleccionada,
                    dtoActualizar);

                if (resultado.Exito)
                {
                    if (resultado.Menu != null)
                    {
                        AplicarMenuCargado(resultado.Menu);
                    }

                    MostrarMensaje(resultado.Mensaje + MensajeQuitados(quitados), "success");
                }
                else
                {
                    MostrarMensaje(resultado.Mensaje + MensajeQuitados(quitados), "success");
                }
            }
            else
            {
                var dtoCrear = new CrearMenuDiarioDto
                {
                    Fecha = FechaSeleccionada,
                    Activo = MenuActivo,
                    Productos = productosDto
                };

                var resultado = await MenuDiarioService.CrearMenuDiarioAsync(dtoCrear);

                if (resultado.Exito)
                {
                    ExisteMenuEnServidor = true;
                    if (resultado.Menu != null)
                    {
                        AplicarMenuCargado(resultado.Menu);
                    }

                    MostrarMensaje(resultado.Mensaje, "success");
                }
                else if (resultado.Mensaje.Contains("Ya existe un menú", StringComparison.OrdinalIgnoreCase))
                {
                    // Si ya existía en el servidor (p. ej. estaba inactivo), actualizamos directamente
                    var dtoActualizar = new ActualizarMenuDiarioDto
                    {
                        Activo = MenuActivo,
                        Productos = productosDto
                    };

                    var resultadoActualizar = await MenuDiarioService.ActualizarMenuDiarioAsync(
                        FechaSeleccionada,
                        dtoActualizar);

                    if (resultadoActualizar.Exito)
                    {
                        ExisteMenuEnServidor = true;
                        if (resultadoActualizar.Menu != null)
                        {
                            AplicarMenuCargado(resultadoActualizar.Menu);
                        }

                        MostrarMensaje(resultadoActualizar.Mensaje, "success");
                    }
                    else
                    {
                        MostrarMensaje(resultadoActualizar.Mensaje, "danger");
                    }
                }
                else
                {
                    MostrarMensaje(resultado.Mensaje, "danger");
                }
            }
        }
        finally
        {
            Guardando = false;
        }
    }

    protected static string ObtenerNombreCategoria(ProductoDto producto)
    {
        if (!string.IsNullOrWhiteSpace(producto.Categoria?.Nombre))
        {
            return producto.Categoria.Nombre;
        }

        return producto.IdCategoria > 0
            ? $"Categoría #{producto.IdCategoria}"
            : "General";
    }

    protected void MostrarMensaje(string mensaje, string tipo)
    {
        MensajeAlerta = mensaje;
        TipoAlerta = tipo;
    }

    protected void LimpiarAlerta()
    {
        MensajeAlerta = null;
    }
    private static string MensajeQuitados(List<string> quitados)
    {
        return quitados.Count > 0
            ? $" Se quitaron por estar desactivados: {string.Join(", ", quitados)}."
            : string.Empty;
    }
    public class ItemMenuSeleccionado
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string CategoriaNombre { get; set; } = string.Empty;
        public string? ImagenUrl { get; set; }
        public decimal PrecioCatalogo { get; set; }
        public decimal PrecioDia { get; set; }
        public bool Disponible { get; set; } = true;
        public bool ProductoActivo { get; set; } = true;
    }
}
