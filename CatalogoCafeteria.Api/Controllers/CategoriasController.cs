
using CatalogoCafeteria.Api.Contracts.Services;
using CatalogoCafeteria.Api.Models;
using CatalogoCafeteria.Shared.Constants;
using CatalogoCafeteria.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoCafeteria.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _service;

    public CategoriasController(ICategoriaService service)
    {
        _service = service;
    }

    private static CategoriaDto Convertir(Categoria c)
    {
        return new CategoriaDto
        {
            IdCategoria = c.Id,
            Nombre = c.Nombre,
            Descripcion = c.Descripcion,
            Activo = c.Activo,
            Orden = c.Orden
        };
    }

    // Consulta pública
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ObtenerCategorias()
    {
        var categorias = await _service.GetCategoriasPublicasAsync();
        return Ok(categorias.Select(Convertir));
    }

    // Consulta administrativa: incluye inactivas
    [HttpGet("admin")]
    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> ObtenerTodas()
    {
        var categorias = await _service.GetCategoriasAdminAsync();
        return Ok(categorias.Select(Convertir));
    }

    // Consultar una categoría
    [HttpGet("{id:int}")]
    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        try
        {
            var categoria = await _service.GetCategoriaByIdAsync(id);

            if (categoria == null)
                return NotFound(new { mensaje = "Categoría no encontrada." });

            return Ok(Convertir(categoria));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    // Registrar categoría
    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Crear([FromBody] CategoriaDto dto)
    {
        try
        {
            var categoria = await _service.CrearCategoriaAsync(dto);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = categoria.Id },
                new
                {
                    mensaje = "Categoría registrada correctamente.",
                    categoria = Convertir(categoria)
                });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    // Actualizar categoría
    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Actualizar(
        int id, [FromBody] CategoriaDto dto)
    {
        try
        {
            var categoria = await _service.ActualizarCategoriaAsync(id, dto);

            return Ok(new
            {
                mensaje = "Categoría actualizada correctamente.",
                categoria = Convertir(categoria)
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    // Baja lógica
    [HttpPatch("{id:int}/desactivar")]
    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Desactivar(int id)
    {
        try
        {
            var categoria = await _service.DesactivarCategoriaAsync(id);

            return Ok(new
            {
                mensaje = "Categoría desactivada correctamente.",
                categoria = Convertir(categoria)
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}
