using System;
using System.Collections.Generic;
using System.Text;

namespace CatalogoCafeteria.Shared.DTOs
{
    public class CategoriaDto
    {
        public int IdCategoria { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public bool Activo { get; set; }

        public List<ProductoDto> Productos { get; set; } = new();

    }
}
