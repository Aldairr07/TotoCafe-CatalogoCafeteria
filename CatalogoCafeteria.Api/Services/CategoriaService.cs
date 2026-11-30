
using CatalogoCafeteria.Api.Contracts.Repositories;
using CatalogoCafeteria.Api.Contracts.Services;
using CatalogoCafeteria.Api.Models;
using CatalogoCafeteria.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CatalogoCafeteria.Api.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _repository;
    private readonly ILogger<CategoriaService> _logger;

    public CategoriaService(
        ICategoriaRepository repository,
        ILogger<CategoriaService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<Categoria?> GetCategoriaByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("ID de categoría inválido.");

        return await _repository.GetCategoriaByIdAsync(id);
    }

    public async Task<IEnumerable<Categoria>> GetCategoriasPublicasAsync()
    {
        return await _repository.GetCategoriasPublicasAsync();
    }

    public async Task<IEnumerable<Categoria>> GetCategoriasAdminAsync()
    {
        return await _repository.GetCategoriasAdminAsync();
    }

    public async Task<Categoria> CrearCategoriaAsync(CategoriaDto dto)
    {
        ValidarDatos(dto);

        string nombre = dto.Nombre.Trim();

        if (await _repository.ExisteNombreAsync(nombre))
            throw new InvalidOperationException(
                "Ya existe una categoría con ese nombre.");

        var categoria = new Categoria
        {
            Nombre = nombre,
            Descripcion = dto.Descripcion?.Trim(),
            Orden = dto.Orden,
            Activo = true
        };

        try
        {
            var creada = await _repository.CrearCategoriaAsync(categoria);
            _logger.LogInformation(
                "Categoría creada correctamente: {CategoriaId} ({Nombre})",
                creada.Id,
                creada.Nombre);
            return creada;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(
                ex,
                "Error de base de datos al crear la categoría '{Nombre}'.",
                nombre);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error inesperado al crear la categoría '{Nombre}'.",
                nombre);
            throw;
        }
    }

    public async Task<Categoria> ActualizarCategoriaAsync(
        int id, CategoriaDto dto)
    {
        if (id <= 0)
            throw new ArgumentException("ID de categoría inválido.");

        var categoria = await _repository.GetCategoriaByIdAsync(id);

        if (categoria == null)
            throw new KeyNotFoundException("Categoría no encontrada.");

        ValidarDatos(dto);

        string nombre = dto.Nombre.Trim();

        if (await _repository.ExisteNombreAsync(nombre, id))
            throw new InvalidOperationException(
                "Ya existe otra categoría con ese nombre.");

        categoria.Nombre = nombre;
        categoria.Descripcion = dto.Descripcion?.Trim();
        categoria.Orden = dto.Orden;

        try
        {
            var actualizada = await _repository.ActualizarCategoriaAsync(categoria);
            _logger.LogInformation(
                "Categoría actualizada correctamente: {CategoriaId} ({Nombre})",
                actualizada.Id,
                actualizada.Nombre);
            return actualizada;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(
                ex,
                "Error de base de datos al actualizar la categoría {CategoriaId}.",
                id);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error inesperado al actualizar la categoría {CategoriaId}.",
                id);
            throw;
        }
    }

    public async Task<Categoria> DesactivarCategoriaAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("ID de categoría inválido.");

        var categoria = await _repository.GetCategoriaByIdAsync(id);

        if (categoria == null)
            throw new KeyNotFoundException("Categoría no encontrada.");

        categoria.Activo = false;

        try
        {
            var desactivada = await _repository.ActualizarCategoriaAsync(categoria);
            _logger.LogInformation(
                "Categoría desactivada correctamente: {CategoriaId} ({Nombre})",
                desactivada.Id,
                desactivada.Nombre);
            return desactivada;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(
                ex,
                "Error de base de datos al desactivar la categoría {CategoriaId}.",
                id);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error inesperado al desactivar la categoría {CategoriaId}.",
                id);
            throw;
        }
    }

    private static void ValidarDatos(CategoriaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ArgumentException("El nombre es obligatorio.");

        if (dto.Nombre.Trim().Length > 100)
            throw new ArgumentException(
                "El nombre no puede superar 100 caracteres.");

        if (dto.Descripcion?.Length > 200)
            throw new ArgumentException(
                "La descripción no puede superar 200 caracteres.");

        if (dto.Orden < 0 || dto.Orden > 9999)
            throw new ArgumentException(
                "El orden debe estar entre 0 y 9999.");
    }
}
