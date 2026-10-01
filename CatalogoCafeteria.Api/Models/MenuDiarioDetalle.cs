namespace CatalogoCafeteria.Api.Models;

public class MenuDiarioDetalle
{
    public int Id { get; set; }
    public bool Disponible { get; set; } = true;
    public decimal? PrecioEspecial { get; set; }

    public int MenuDiarioId { get; set; }
    public virtual MenuDiario MenuDiario { get; set; } = null!;

    public int ProductoId { get; set; }
    public virtual Producto Producto { get; set; } = null!;
}