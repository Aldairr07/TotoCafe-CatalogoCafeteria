using System;
using System.Collections.Generic;
using System.Text;

namespace CatalogoCafeteria.Shared.DTOs
{
    public class RolDto
    {
        public int IdRol { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }

        public List<UsuarioDto> Usuarios { get; set; } = new();

    }
}
