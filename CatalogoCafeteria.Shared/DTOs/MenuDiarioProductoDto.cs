using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CatalogoCafeteria.Shared.DTOs
{
    public class MenuDiarioProductoDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un producto válido.")]
        public int IdProducto { get; set; }

        // Opcional: si no se envía, se usa el precio actual del producto
        [Range(0.01, 9999.99, ErrorMessage = "El precio del día debe estar entre 0.01 y 9999.99.")]
        public decimal? PrecioDia { get; set; }

        public bool Disponible { get; set; } = true;

    }
}
