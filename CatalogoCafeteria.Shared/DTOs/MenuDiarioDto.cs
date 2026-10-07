using System;
using System.Collections.Generic;
using System.Text;

namespace CatalogoCafeteria.Shared.DTOs
{
    public class MenuDiarioDto
    {
        public int IdMenu { get; set; }
        public DateOnly Fecha { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }

        public string CreadoPorId { get; set; } = string.Empty;
        public string? CreadoPorNombre { get; set; }
        public List<MenuDiarioDetalleDto> Detalles { get; set; } = new();
    }
}
