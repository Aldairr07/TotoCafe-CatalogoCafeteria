namespace CatalogoCafeteria.Api.Models;

public class Categoria
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;
    public int Orden { get; set; }

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}