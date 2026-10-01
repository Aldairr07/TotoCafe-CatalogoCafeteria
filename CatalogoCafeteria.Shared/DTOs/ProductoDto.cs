using System;
using System.Collections.Generic;
using System.Text;

namespace CatalogoCafeteria.Shared.DTOs
{
    public class ProductoDto
    {
        public int IdProducto { get; set; }
        public int IdCategoria { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public string? ImagenUrl { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaRegistro { get; set; }

        public CategoriaDto? Categoria { get; set; }

        public List<MenuDiarioDetalleDto> MenusDiarios { get; set; } = new();
    }
}
