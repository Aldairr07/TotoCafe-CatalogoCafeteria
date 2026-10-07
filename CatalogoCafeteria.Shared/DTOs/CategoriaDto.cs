using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CatalogoCafeteria.Shared.DTOs
{
    public class CategoriaDto
    {
        public int IdCategoria { get; set; }

        [Required(ErrorMessage = "El nombre de la categoría es requerido.")]
        [MaxLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(200, ErrorMessage = "La descripción no puede exceder 200 caracteres.")]
        public string? Descripcion { get; set; }

        public bool Activo { get; set; }

        [Range(0, 9999, ErrorMessage = "El orden debe estar entre 0 y 9999.")]
        public int Orden { get; set; }

    }
}
