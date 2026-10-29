using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CatalogoCafeteria.Shared.DTOs
{
    public class MenuDiarioDto
    {
        public int IdMenu { get; set; }

        [Required(ErrorMessage = "La fecha del menú es requerida.")]
        public DateOnly Fecha { get; set; }

        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }

        [Required(ErrorMessage = "El usuario creador es requerido.")]
        [StringLength(128, ErrorMessage = "El ID del usuario no puede exceder 128 caracteres.")]
        public string CreadoPorId { get; set; } = string.Empty;

        [MaxLength(150, ErrorMessage = "El nombre del usuario no puede exceder 150 caracteres.")]
        public string? CreadoPorNombre { get; set; }

        [Required(ErrorMessage = "El menú debe tener al menos un detalle.")]
        public List<MenuDiarioDetalleDto> Detalles { get; set; } = new();
    }
}
