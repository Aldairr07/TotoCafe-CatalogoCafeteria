
using System;
using System.Linq;
using System.Threading.Tasks;
using CatalogoCafeteria.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CatalogoCafeteria.Api.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(
        IServiceProvider services,
        IConfiguration configuration)
    {
        using var scope = services.CreateScope();

        var dbContext =
            scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await dbContext.Database.MigrateAsync();

        // Crear categorías iniciales si no existen
        if (!await dbContext.Categorias.AnyAsync())
        {
            dbContext.Categorias.AddRange(
                new Categoria
                {
                    Nombre = "Bebidas Calientes",
                    Descripcion = "Café, té y chocolate caliente",
                    Activo = true,
                    Orden = 1
                },
                new Categoria
                {
                    Nombre = "Panadería y Postres",
                    Descripcion = "Panes recién horneados y pastelería",
                    Activo = true,
                    Orden = 2
                },
                new Categoria
                {
                    Nombre = "Temporada (Inactiva)",
                    Descripcion = "Categoría inactiva para pruebas de validación",
                    Activo = false,
                    Orden = 3
                });

            await dbContext.SaveChangesAsync();
        }

        // Obtener administradores de roles y usuarios
        var roleManager =
            scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

        var userManager =
            scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // Crear roles iniciales
        string[] roles =
        {
            "Cliente",
            "Administrador"
        };

        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var role = new ApplicationRole
                {
                    Name = roleName,
                    Descripcion = roleName == "Administrador"
                        ? "Usuario con permisos administrativos"
                        : "Usuario cliente del sistema"
                };

                var roleResult =
                    await roleManager.CreateAsync(role);

                if (!roleResult.Succeeded)
                {
                    var errors = string.Join(
                        ", ",
                        roleResult.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(
                        $"No se pudo crear el rol {roleName}: {errors}");
                }
            }
        }

        // Obtener credenciales desde User Secrets o variables de entorno
        var adminEmail = configuration["SeedAdmin:Email"];
        var adminPassword = configuration["SeedAdmin:Password"];

        // Verificar que existan las credenciales
        if (string.IsNullOrWhiteSpace(adminEmail) ||
            string.IsNullOrWhiteSpace(adminPassword))
        {
            return;
        }

        // Validar longitud mínima de contraseña
        if (adminPassword.Length < 8)
        {
            throw new InvalidOperationException(
                "La contraseña del administrador debe tener al menos 8 caracteres.");
        }

        // Buscar administrador existente
        var adminUser =
            await userManager.FindByEmailAsync(adminEmail);

        // Crear administrador si no existe
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                NombreCompleto = "Administrador"
            };

            var createResult =
                await userManager.CreateAsync(
                    adminUser,
                    adminPassword);

            if (!createResult.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    createResult.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"No se pudo crear el administrador: {errors}");
            }
        }
        else
        {
            // Comprobar si la contraseña coincide
            var passwordCorrecto =
                await userManager.CheckPasswordAsync(
                    adminUser,
                    adminPassword);

            // Actualizar contraseña si es diferente
            if (!passwordCorrecto)
            {
                var resetToken =
                    await userManager.GeneratePasswordResetTokenAsync(
                        adminUser);

                var resetResult =
                    await userManager.ResetPasswordAsync(
                        adminUser,
                        resetToken,
                        adminPassword);

                if (!resetResult.Succeeded)
                {
                    var errors = string.Join(
                        ", ",
                        resetResult.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(
                        $"No se pudo actualizar la contraseña del administrador: {errors}");
                }
            }
        }

        // Asignar rol Administrador si todavía no lo tiene
        if (!await userManager.IsInRoleAsync(
                adminUser,
                "Administrador"))
        {
            var roleResult =
                await userManager.AddToRoleAsync(
                    adminUser,
                    "Administrador");

            if (!roleResult.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    roleResult.Errors.Select(e => e.Description));

                throw new InvalidOperationException(
                    $"No se pudo asignar el rol Administrador: {errors}");
            }
        }
    }
}



