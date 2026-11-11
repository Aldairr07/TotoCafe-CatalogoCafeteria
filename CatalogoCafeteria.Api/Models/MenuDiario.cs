namespace CatalogoCafeteria.Api.Models;

public class MenuDiario
{
    public int Id { get; set; }

    public DateOnly Fecha { get; set; }

    public bool Activo { get; set; } = true;

    public string CreadoPorId { get; set; } = null!;

    public virtual ApplicationUser CreadoPor { get; set; } = null!;

    public virtual ICollection<MenuDiarioDetalle> Detalles { get; set; }
        = new List<MenuDiarioDetalle>();
}