using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CatalogoCafeteria.Shared.DTOs
{
    public class UsuarioDto
    {
        [Required(ErrorMessage = "El ID del usuario es requerido.")]
        [StringLength(128, ErrorMessage = "El ID del usuario no puede exceder 128 caracteres.")]
        public string IdUsuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del usuario es requerido.")]
        [MaxLength(150, ErrorMessage = "El nombre no puede exceder 150 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es requerido.")]
        [EmailAddress(ErrorMessage = "El formato del correo no es válido.")]
        [MaxLength(256, ErrorMessage = "El correo no puede exceder 256 caracteres.")]
        public string Correo { get; set; } = string.Empty;

        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }

        public List<string> Roles { get; set; } = new();

    }
}
