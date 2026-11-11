using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CatalogoCafeteria.Shared.DTOs
{
    public class CrearMenuDiarioDto : ActualizarMenuDiarioDto
    {
        [Required(ErrorMessage = "La fecha del menú es requerida.")]
        public DateOnly? Fecha { get; set; }

    }
}
