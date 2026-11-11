using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CatalogoCafeteria.Shared.DTOs
{
    public class ActualizarMenuDiarioDto
    {
        public bool Activo { get; set; } = true;

        [Required(ErrorMessage = "Debe enviar la lista de productos del menú.")]
        [MinLength(1, ErrorMessage = "El menú debe incluir al menos un producto.")]
        public List<MenuDiarioProductoDto> Productos { get; set; } = new();

    }
}
