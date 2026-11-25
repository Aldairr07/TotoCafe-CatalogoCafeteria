using CatalogoCafeteria.Services;
using CatalogoCafeteria.Shared.DTOs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace CatalogoCafeteria.Pages.Administrador
{
    public partial class CrearProducto : ComponentBase
    {
        [Inject]
        protected ProductoApiService ProductoService { get; set; } = default!;

        [Inject]
        protected CategoriaApiService CategoriaService { get; set; } = default!;

        protected List<CategoriaDto> Categorias { get; set; } = new();

        protected bool CargandoCategorias { get; set; }

        protected string? MensajeCategorias { get; set; }

        [Parameter]
        public int? IdProducto { get; set; }

        [Parameter]
        public ProductoDto? ProductoInicial { get; set; }

        [Parameter]
        public bool ModoIntegrado { get; set; }

        [Parameter]
        public EventCallback<string> OnGuardadoExitoso { get; set; }

        [Parameter]
        public EventCallback OnCancelar { get; set; }

        protected bool EsModoEdicion => IdProducto.HasValue && IdProducto.Value > 0;

        protected ProductoDto Producto { get; set; } = new()
        {
            Activo = true
        };

        protected string? Mensaje { get; set; }

        protected bool RegistroExitoso { get; set; }

        protected bool Guardando { get; set; }

        protected bool CargandoProducto { get; set; }

        private int? _ultimoIdCargado;

        protected override async Task OnInitializedAsync()
        {
            await CargarCategoriasAsync();
        }

        private async Task CargarCategoriasAsync()
        {
            CargandoCategorias = true;
            MensajeCategorias = null;

            try
            {
                var resultado = await CategoriaService.ObtenerCategoriasAdminAsync();

                if (resultado.Exito)
                {
                    Categorias = resultado.Categorias
                        .OrderBy(c => c.Orden)
                        .ThenBy(c => c.Nombre)
                        .ToList();
                }
                else
                {
                    MensajeCategorias = resultado.Mensaje;
                }
            }
            finally
            {
                CargandoCategorias = false;
            }
        }

        protected override async Task OnParametersSetAsync()
        {
            if (EsModoEdicion)
            {
                if (_ultimoIdCargado != IdProducto)
                {
                    _ultimoIdCargado = IdProducto;
                    Mensaje = null;

                    if (ProductoInicial != null && ProductoInicial.IdProducto == IdProducto!.Value)
                    {
                        Producto = ClonarProducto(ProductoInicial);
                    }
                    else
                    {
                        await CargarProductoPorIdAsync(IdProducto!.Value);
                    }
                }
            }
            else if (_ultimoIdCargado != null)
            {
                _ultimoIdCargado = null;
                Mensaje = null;
                Producto = new ProductoDto
                {
                    Activo = true
                };
            }
        }

        private async Task CargarProductoPorIdAsync(int id)
        {
            CargandoProducto = true;
            Mensaje = null;

            try
            {
                var resultado = await ProductoService.ObtenerProductoPorIdAsync(id);
                if (resultado.Exito && resultado.Producto != null)
                {
                    Producto = ClonarProducto(resultado.Producto);
                }
                else
                {
                    RegistroExitoso = false;
                    Mensaje = resultado.Mensaje;
                }
            }
            finally
            {
                CargandoProducto = false;
            }
        }

        protected IBrowserFile? ArchivoImagen { get; set; }

        protected void NormalizarImagenUrl()
        {
            if (string.IsNullOrWhiteSpace(Producto.ImagenUrl))
            {
                Producto.ImagenUrl = null;
            }
        }

        protected void QuitarImagenActual()
        {
            Producto.ImagenUrl = null;
        }

        // Sube la imagen seleccionada (si existe). Devuelve null si todo salió bien
        // o no había imagen; en caso contrario, el mensaje de error.
        private async Task<string?> SubirImagenSiExisteAsync(int idProducto)
        {
            if (ArchivoImagen == null)
                return null;

            var resultado = await ProductoService.SubirImagenProductoAsync(idProducto, ArchivoImagen);

            if (resultado.Exito)
            {
                Producto.ImagenUrl = resultado.ImagenUrl ?? Producto.ImagenUrl;
                ArchivoImagen = null;
                return null;
            }

            return resultado.Mensaje;
        }

        protected async Task GuardarProducto()
        {
            if (Guardando)
                return;

            Guardando = true;
            Mensaje = null;
            RegistroExitoso = false;

            try
            {
                NormalizarImagenUrl();

                if (EsModoEdicion)
                {
                    var resultado = await ProductoService.ActualizarProductoAsync(
                        IdProducto!.Value,
                        Producto);

                    RegistroExitoso = resultado.Exito;
                    Mensaje = resultado.Mensaje;

                    if (resultado.Exito)
                    {
                        var errorImagen = await SubirImagenSiExisteAsync(IdProducto!.Value);
                        if (errorImagen != null)
                        {
                            RegistroExitoso = false;
                            Mensaje = $"Producto actualizado, pero la imagen no se pudo subir: {errorImagen}";
                        }

                        if (OnGuardadoExitoso.HasDelegate)
                        {
                            await OnGuardadoExitoso.InvokeAsync(Mensaje);
                        }
                    }
                }
                else
                {
                    var resultado = await ProductoService.CrearProductoAsync(Producto);

                    RegistroExitoso = resultado.Exito;
                    Mensaje = resultado.Mensaje;

                    if (resultado.Exito)
                    {
                        if (ArchivoImagen != null)
                        {
                            string? errorImagen = resultado.IdProducto is int idNuevo
                                ? await SubirImagenSiExisteAsync(idNuevo)
                                : "no se obtuvo el ID del producto creado.";

                            if (errorImagen != null)
                            {
                                RegistroExitoso = false;
                                Mensaje = $"Producto registrado, pero la imagen no se pudo subir: {errorImagen} Puedes editarlo para cargarla de nuevo.";
                            }
                        }

                        Producto = new ProductoDto
                        {
                            Activo = true
                        };
                        ArchivoImagen = null;

                        if (OnGuardadoExitoso.HasDelegate)
                        {
                            await OnGuardadoExitoso.InvokeAsync(Mensaje);
                        }
                    }
                }
            }
            finally
            {
                Guardando = false;
            }
        }

        protected Task RegistrarProducto() => GuardarProducto();

        protected async Task CancelarAsync()
        {
            if (OnCancelar.HasDelegate)
            {
                await OnCancelar.InvokeAsync();
            }
        }

        private static ProductoDto ClonarProducto(ProductoDto origen)
        {
            return new ProductoDto
            {
                IdProducto = origen.IdProducto,
                IdCategoria = origen.IdCategoria,
                Nombre = origen.Nombre,
                Descripcion = origen.Descripcion,
                Precio = origen.Precio,
                ImagenUrl = string.IsNullOrWhiteSpace(origen.ImagenUrl) ? null : origen.ImagenUrl,
                Activo = origen.Activo,
                Categoria = origen.Categoria
            };
        }
    }
}
