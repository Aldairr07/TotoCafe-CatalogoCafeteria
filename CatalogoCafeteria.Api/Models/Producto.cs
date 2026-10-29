namespace CatalogoCafeteria.Api.Models;

public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public string? ImagenUrl { get; set; }
    public bool Activo { get; set; } = true;

    public int CategoriaId { get; set; }
    public virtual Categoria Categoria { get; set; } = null!;

    public virtual ICollection<MenuDiarioDetalle> MenuDiarioDetalles { get; set; } = new List<MenuDiarioDetalle>();
}