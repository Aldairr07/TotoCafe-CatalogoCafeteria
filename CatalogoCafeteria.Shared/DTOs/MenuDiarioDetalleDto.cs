using System;
using System.Collections.Generic;
using System.Text;

namespace CatalogoCafeteria.Shared.DTOs
{
    public class MenuDiarioDetalleDto
    {
        public int IdDetalle { get; set; }
        public int IdMenu { get; set; }
        public int IdProducto { get; set; }
        public bool Disponible { get; set; }
        public decimal? PrecioEspecial { get; set; }

        public MenuDiarioDto? MenuDiario { get; set; }

        public ProductoDto? Producto { get; set; }
    }
}
