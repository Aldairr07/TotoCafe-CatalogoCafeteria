using CatalogoCafeteria.Api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CatalogoCafeteria.Api.Data;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser, ApplicationRole, string>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Categoria> Categorias => Set<Categoria>();

    public DbSet<Producto> Productos => Set<Producto>();

    public DbSet<MenuDiario> MenuDiarios => Set<MenuDiario>();

    public DbSet<MenuDiarioDetalle> MenuDiarioDetalles
        => Set<MenuDiarioDetalle>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        

        builder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.Descripcion)
                .HasMaxLength(500);

            entity.HasIndex(e => e.Nombre)
                .IsUnique();

            entity.HasMany(e => e.Productos)
                .WithOne(p => p.Categoria)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

       
        builder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(e => e.Descripcion)
                .HasMaxLength(500);

            entity.Property(e => e.ImagenUrl)
                .HasMaxLength(300);

            entity.Property(e => e.Precio)
                .HasPrecision(18, 2);

            entity.HasIndex(e => e.Nombre);

            entity.HasIndex(e => e.CategoriaId);
        });


        builder.Entity<MenuDiario>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Fecha)
                .HasColumnType("date")
                .IsRequired();

            entity.Property(e => e.CreadoPorId)
                .IsRequired();

            
            entity.HasIndex(e => e.Fecha)
                .IsUnique();

            entity.HasIndex(e => e.CreadoPorId);

          
            entity.HasOne(e => e.CreadoPor)
                .WithMany(u => u.MenusCreados)
                .HasForeignKey(e => e.CreadoPorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.Detalles)
                .WithOne(d => d.MenuDiario)
                .HasForeignKey(d => d.MenuDiarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });

       

        builder.Entity<MenuDiarioDetalle>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.PrecioDia)
                .HasPrecision(18, 2);

            entity.HasIndex(e => e.ProductoId);

           
            entity.HasIndex(e => new
            {
                e.MenuDiarioId,
                e.ProductoId
            })
            .IsUnique();

            entity.HasOne(e => e.Producto)
                .WithMany(p => p.MenuDiarioDetalles)
                .HasForeignKey(e => e.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            
            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_MenuDiarioDetalle_PrecioDia",
                    "[PrecioDia] > 0");
            });
        });

      
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(e => e.NombreCompleto)
                .HasMaxLength(200);
        });

        builder.Entity<ApplicationRole>(entity =>
        {
            entity.Property(e => e.Descripcion)
                .HasMaxLength(300);
        });
    }
}