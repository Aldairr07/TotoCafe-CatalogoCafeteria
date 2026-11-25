using CatalogoCafeteria.Shared.DTOs;

namespace CatalogoCafeteria.Models;

/// <summary>
/// Producto listo para mostrarse en el catálogo público, con el precio
/// correspondiente a la vista actual (catálogo completo o menú del día).
/// </summary>
public class ProductoCatalogoItem
{
    public int IdProducto { get; set; }

    public int IdCategoria { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public string? ImagenUrl { get; set; }

    public bool Activo { get; set; }

    public CategoriaDto? Categoria { get; set; }

    /// <summary>Precio habitual del producto.</summary>
    public decimal PrecioOriginal { get; set; }

    /// <summary>Precio que debe mostrarse: habitual o especial del día.</summary>
    public decimal PrecioActual { get; set; }

    public bool EsPrecioEspecial => PrecioOriginal != PrecioActual;

    public static ProductoCatalogoItem DesdeProducto(ProductoDto producto)
    {
        return new ProductoCatalogoItem
        {
            IdProducto = producto.IdProducto,
            IdCategoria = producto.IdCategoria,
            Nombre = producto.Nombre,
            Descripcion = producto.Descripcion,
            ImagenUrl = producto.ImagenUrl,
            Activo = producto.Activo,
            Categoria = producto.Categoria,
            PrecioOriginal = producto.Precio,
            PrecioActual = producto.Precio
        };
    }

    public static ProductoCatalogoItem DesdeDetalleMenu(MenuDiarioDetalleDto detalle)
    {
        var producto = detalle.Producto
            ?? throw new ArgumentException("El detalle del menú no incluye el producto.", nameof(detalle));

        return new ProductoCatalogoItem
        {
            IdProducto = producto.IdProducto,
            IdCategoria = producto.IdCategoria,
            Nombre = producto.Nombre,
            Descripcion = producto.Descripcion,
            ImagenUrl = producto.ImagenUrl,
            Activo = producto.Activo,
            Categoria = producto.Categoria,
            PrecioOriginal = producto.Precio,
            PrecioActual = detalle.PrecioEspecial ?? producto.Precio
        };
    }
}
