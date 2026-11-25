using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CatalogoCafeteria.Shared.DTOs
{
    public class MenuDiarioDetalleDto
    {
        public int IdDetalle { get; set; }

        [Required(ErrorMessage = "El ID del menú es requerido.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe proporcionar un menú válido.")]
        public int IdMenu { get; set; }

        [Required(ErrorMessage = "El ID del producto es requerido.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un producto válido...")]
        public int IdProducto { get; set; }

        public bool Disponible { get; set; }

        [Range(0.01, 9999.99, ErrorMessage = "El precio especial debe estar entre 0.01 y 9999.99.")]
        public decimal? PrecioEspecial { get; set; }

        public ProductoDto? Producto { get; set; }
    }
}
