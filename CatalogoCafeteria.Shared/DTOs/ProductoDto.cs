using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CatalogoCafeteria.Shared.DTOs
{
    public class ProductoDto
    {
        public int IdProducto { get; set; }

        [Required(ErrorMessage = "La categoría es requerida.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una categoría válida.")]
        public int IdCategoria { get; set; }

        [Required(ErrorMessage = "El nombre del producto es requerido.")]
        [MaxLength(150, ErrorMessage = "El nombre no puede exceder 150 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres.")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El precio es requerido.")]
        [Range(0.01, 9999.99, ErrorMessage = "El precio debe estar entre 0.01 y 9999.99.")]
        public decimal Precio { get; set; }

        [Url(ErrorMessage = "La URL de la imagen debe ser válida.")]
        public string? ImagenUrl { get; set; }

        public bool Activo { get; set; }
        public DateTime FechaRegistro { get; set; }

        public CategoriaDto? Categoria { get; set; }

    }
}
