using CatalogoCafeteria.Services;
using CatalogoCafeteria.Shared.DTOs;
using Microsoft.AspNetCore.Components;

namespace CatalogoCafeteria.Pages.Administrador
{
    public partial class CrearProducto : ComponentBase
    {
        [Inject]
        protected ProductoApiService ProductoService { get; set; } = default!;

        protected ProductoDto Producto { get; set; } = new()
        {
            Activo = true
        };

        protected string? Mensaje { get; set; }

        protected bool RegistroExitoso { get; set; }

        protected bool Guardando { get; set; }

        protected async Task RegistrarProducto()
        {
            if (Guardando)
                return;

            Guardando = true;
            Mensaje = null;
            RegistroExitoso = false;

            try
            {
                var resultado = await ProductoService.CrearProductoAsync(Producto);

                RegistroExitoso = resultado.Exito;
                Mensaje = resultado.Mensaje;

                if (resultado.Exito)
                {
                    Producto = new ProductoDto
                    {
                        Activo = true
                    };
                }
            }
            finally
            {
                Guardando = false;
            }
        }
    }
}
