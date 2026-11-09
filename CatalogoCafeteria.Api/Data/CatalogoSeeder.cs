
using CatalogoCafeteria.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogoCafeteria.Api.Data;

public static class CatalogoSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        // 1. Crear categorías si todavía no existen.
        var bebidas = await db.Categorias
            .FirstOrDefaultAsync(c => c.Nombre == "Bebidas");

        if (bebidas == null)
        {
            bebidas = new Categoria
            {
                Nombre = "Bebidas",
                Descripcion = "Bebidas frías y calientes"
            };

            db.Categorias.Add(bebidas);
        }

        var comidas = await db.Categorias
            .FirstOrDefaultAsync(c => c.Nombre == "Comidas");

        if (comidas == null)
        {
            comidas = new Categoria
            {
                Nombre = "Comidas",
                Descripcion = "Alimentos preparados"
            };

            db.Categorias.Add(comidas);
        }

        var postres = await db.Categorias
            .FirstOrDefaultAsync(c => c.Nombre == "Postres");

        if (postres == null)
        {
            postres = new Categoria
            {
                Nombre = "Postres",
                Descripcion = "Postres y repostería"
            };

            db.Categorias.Add(postres);
        }

        await db.SaveChangesAsync();

        // 2. Crear productos si todavía no existen.
        if (!await db.Productos.AnyAsync(p => p.Nombre == "Café Americano"))
        {
            db.Productos.Add(new Producto
            {
                Nombre = "Café Americano",
                Descripcion = "Café americano caliente",
                Precio = 35.00m,
                CategoriaId = bebidas.Id
            });
        }

        if (!await db.Productos.AnyAsync(p => p.Nombre == "Chilaquiles"))
        {
            db.Productos.Add(new Producto
            {
                Nombre = "Chilaquiles",
                Descripcion = "Chilaquiles tradicionales",
                Precio = 75.00m,
                CategoriaId = comidas.Id
            });
        }

        if (!await db.Productos.AnyAsync(p => p.Nombre == "Pastel de Chocolate"))
        {
            db.Productos.Add(new Producto
            {
                Nombre = "Pastel de Chocolate",
                Descripcion = "Rebanada de pastel de chocolate",
                Precio = 45.00m,
                CategoriaId = postres.Id
            });
        }

        await db.SaveChangesAsync();
    }
}
