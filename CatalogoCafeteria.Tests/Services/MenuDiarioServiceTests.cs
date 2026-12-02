using CatalogoCafeteria.Api.Contracts.Repositories;
using CatalogoCafeteria.Api.Models;
using CatalogoCafeteria.Api.Services;
using CatalogoCafeteria.Shared.DTOs;
using Moq;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace CatalogoCafeteria.Tests.Services
{
    public class MenuDiarioServiceTests
    {
        [Fact]
        public async Task GetMenuPublicoByFechaAsync_SinMenu_DevuelveNull()
        {
            // Preparar: el repositorio simulado no encuentra menú para la fecha
            var fecha = new DateOnly(2026, 12, 1);
            var repositorio = new Mock<IMenuDiarioRepository>();
            repositorio
                .Setup(r => r.GetMenuPublicoByFechaAsync(fecha))
                .ReturnsAsync((MenuDiario?)null);

            var servicio = new MenuDiarioService(
                repositorio.Object,
                NullLogger<MenuDiarioService>.Instance);

            // Ejecutar
            var resultado = await servicio.GetMenuPublicoByFechaAsync(fecha);

            // Verificar
            Assert.Null(resultado);
            repositorio.Verify(r => r.GetMenuPublicoByFechaAsync(fecha), Times.Once);
        }
        private static readonly DateOnly FechaMenu = new(2026, 12, 10);
        private const string UsuarioId = "admin-123";

        private readonly Mock<IMenuDiarioRepository> _repositorio = new();
        private readonly MenuDiarioService _servicio;
        private MenuDiario? _menuGuardado;

        public MenuDiarioServiceTests()
        {
            _servicio = new MenuDiarioService(_repositorio.Object, NullLogger<MenuDiarioService>.Instance);
        }

        private static Producto NuevoProducto(int id, decimal precio, bool activo = true, bool categoriaActiva = true) =>
            new()
            {
                Id = id,
                Nombre = $"Producto {id}",
                Precio = precio,
                Activo = activo,
                Categoria = new Categoria { Nombre = "Bebidas", Activo = categoriaActiva }
            };

        private static CrearMenuDiarioDto Dto(params MenuDiarioProductoDto[] productos) =>
            new() { Fecha = FechaMenu, Productos = productos.ToList() };

        // El repositorio simulado solo "encuentra" los productos indicados
        private void ConfigurarProductos(params Producto[] productos) =>
            _repositorio.Setup(r => r.GetProductosByIdsAsync(It.IsAny<List<int>>()))
                .ReturnsAsync((List<int> ids) => productos.Where(p => ids.Contains(p.Id)).ToList());

        // La fecha no tiene menú y se guarda lo que el servicio manda al repositorio
        private void ConfigurarCreacion()
        {
            _repositorio.Setup(r => r.ExistsMenuByFechaAsync(FechaMenu)).ReturnsAsync(false);
            _repositorio.Setup(r => r.CreateMenuAsync(It.IsAny<MenuDiario>()))
                .Callback<MenuDiario>(m => _menuGuardado = m)
                .ReturnsAsync((MenuDiario m) => m);
        }

        // Actividades 1 y 6: crea el menú y usa el precio del producto si no se envía PrecioDia
        [Fact]
        public async Task CreateMenuAsync_MenuValido_GuardaDetallesYUsaPrecioDelProducto()
        {
            ConfigurarCreacion();
            ConfigurarProductos(NuevoProducto(1, 35m), NuevoProducto(2, 55m));

            var dto = Dto(
                new MenuDiarioProductoDto { IdProducto = 1, PrecioDia = 30m },
                new MenuDiarioProductoDto { IdProducto = 2 }); // sin PrecioDia

            await _servicio.CreateMenuAsync(dto, UsuarioId);

            _repositorio.Verify(r => r.CreateMenuAsync(It.IsAny<MenuDiario>()), Times.Once);
            Assert.Equal(UsuarioId, _menuGuardado!.CreadoPorId);
            Assert.Contains(_menuGuardado.Detalles, d => d.ProductoId == 1 && d.PrecioDia == 30m);
            Assert.Contains(_menuGuardado.Detalles, d => d.ProductoId == 2 && d.PrecioDia == 55m);
        }

        // Actividad 2: la fecha ya tiene menú
        [Fact]
        public async Task CreateMenuAsync_FechaConMenu_LanzaArgumentException()
        {
            _repositorio.Setup(r => r.ExistsMenuByFechaAsync(FechaMenu)).ReturnsAsync(true);

            await Assert.ThrowsAsync<ArgumentException>(
                () => _servicio.CreateMenuAsync(Dto(new MenuDiarioProductoDto { IdProducto = 1 }), UsuarioId));

            _repositorio.Verify(r => r.CreateMenuAsync(It.IsAny<MenuDiario>()), Times.Never);
        }

        // Actividades 3, 4 y 5: productos repetidos, inexistentes, inactivos o de categoría inactiva
        [Theory]
        [InlineData("repetido", "No se puede asignar el mismo producto más de una vez.")]
        [InlineData("inexistente", "Uno o más productos no existen.")]
        [InlineData("inactivo", "No se pueden asignar productos inactivos.")]
        [InlineData("categoriaInactiva", "No se pueden asignar productos inactivos.")]
        public async Task CreateMenuAsync_ProductosInvalidos_LanzaArgumentException(string caso, string mensaje)
        {
            ConfigurarCreacion();
            ConfigurarProductos(caso switch
            {
                "inactivo" => NuevoProducto(1, 35m, activo: false),
                "categoriaInactiva" => NuevoProducto(1, 35m, categoriaActiva: false),
                _ => NuevoProducto(1, 35m)
            });

            var ids = caso switch
            {
                "repetido" => new[] { 1, 1 },
                "inexistente" => new[] { 1, 99 },
                _ => new[] { 1 }
            };

            var dto = Dto(ids.Select(id => new MenuDiarioProductoDto { IdProducto = id }).ToArray());

            var error = await Assert.ThrowsAsync<ArgumentException>(() => _servicio.CreateMenuAsync(dto, UsuarioId));

            Assert.Equal(mensaje, error.Message);
            _repositorio.Verify(r => r.CreateMenuAsync(It.IsAny<MenuDiario>()), Times.Never);
        }

        // Actividad 7: actualizar quita, agrega y modifica en una sola operación
        [Fact]
        public async Task UpdateMenuAsync_QuitaAgregaYModificaDetalles()
        {
            var menu = new MenuDiario
            {
                Fecha = FechaMenu,
                Detalles = new List<MenuDiarioDetalle>
                {
                    new MenuDiarioDetalle { Id = 10, ProductoId = 1, PrecioDia = 35m },
                    new MenuDiarioDetalle { Id = 11, ProductoId = 2, PrecioDia = 55m }
                }
            };
            List<MenuDiarioDetalle>? eliminados = null;

            _repositorio.Setup(r => r.GetMenuParaEditarAsync(FechaMenu)).ReturnsAsync(menu);
            _repositorio.Setup(r => r.UpdateMenuAsync(menu, It.IsAny<IEnumerable<MenuDiarioDetalle>>()))
                .Callback<MenuDiario, IEnumerable<MenuDiarioDetalle>>((_, e) => eliminados = e.ToList())
                .Returns(Task.CompletedTask);
            ConfigurarProductos(NuevoProducto(1, 35m), NuevoProducto(3, 65m));

            // Sigue el 1 (con cambios), entra el 3 y ya no viene el 2
            var dto = new ActualizarMenuDiarioDto
            {
                Activo = false,
                Productos = new List<MenuDiarioProductoDto>
                {
                    new MenuDiarioProductoDto { IdProducto = 1, PrecioDia = 32m, Disponible = false },
                    new MenuDiarioProductoDto { IdProducto = 3 }
                }
            };

            await _servicio.UpdateMenuAsync(FechaMenu, dto);

            Assert.Equal(2, Assert.Single(eliminados!).ProductoId);                          // quitó el 2
            var modificado = menu.Detalles.Single(d => d.ProductoId == 1);
            Assert.Equal(10, modificado.Id);                                                 // mismo registro
            Assert.Equal(32m, modificado.PrecioDia);
            Assert.False(modificado.Disponible);
            Assert.Equal(65m, menu.Detalles.Single(d => d.ProductoId == 3).PrecioDia);       // agregó el 3
            Assert.False(menu.Activo);
        }

        // Actividad 8: actualizar un menú que no existe
        [Fact]
        public async Task UpdateMenuAsync_MenuNoExiste_LanzaKeyNotFoundException()
        {
            _repositorio.Setup(r => r.GetMenuParaEditarAsync(FechaMenu)).ReturnsAsync((MenuDiario?)null);

            var dto = new ActualizarMenuDiarioDto
            {
                Productos = new List<MenuDiarioProductoDto> { new MenuDiarioProductoDto { IdProducto = 1 } }
            };

            await Assert.ThrowsAsync<KeyNotFoundException>(() => _servicio.UpdateMenuAsync(FechaMenu, dto));

            _repositorio.Verify(
                r => r.UpdateMenuAsync(It.IsAny<MenuDiario>(), It.IsAny<IEnumerable<MenuDiarioDetalle>>()),
                Times.Never);
        }
    }
}
