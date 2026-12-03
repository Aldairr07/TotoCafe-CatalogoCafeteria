using CatalogoCafeteria.Api.Contracts.Repositories;
using CatalogoCafeteria.Api.Models;
using CatalogoCafeteria.Api.Services;
using CatalogoCafeteria.Shared.DTOs;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace CatalogoCafeteria.Tests.Services
{
    public class ProductoServiceTests
    {
        private readonly Mock<IProductoRepository> _productos = new();
        private readonly Mock<ICategoriaRepository> _categorias = new();
        private readonly ProductoService _servicio;

        public ProductoServiceTests()
        {
            _servicio = new ProductoService(
                _productos.Object,
                _categorias.Object,
                NullLogger<ProductoService>.Instance);

            // Por defecto, la categoría 1 existe y está activa
            _categorias.Setup(r => r.GetCategoriaByIdAsync(1))
                .ReturnsAsync(new Categoria { Id = 1, Nombre = "Bebidas", Activo = true });

            // El repositorio devuelve el mismo producto que recibe
            _productos.Setup(r => r.CreateProductoAsync(It.IsAny<Producto>()))
                .ReturnsAsync((Producto p) => p);
            _productos.Setup(r => r.UpdateProductoAsync(It.IsAny<Producto>()))
                .ReturnsAsync((Producto p) => p);
        }

        private static ProductoDto Dto(string nombre = "Café americano", decimal precio = 35m, int idCategoria = 1) =>
            new() { Nombre = nombre, Precio = precio, IdCategoria = idCategoria, Activo = true };

        // Crear con datos válidos
        [Fact]
        public async Task CreateProductoAsync_DatosValidos_CreaProductoActivo()
        {
            var creado = await _servicio.CreateProductoAsync(Dto(nombre: "  Café americano  "));

            _productos.Verify(r => r.CreateProductoAsync(It.IsAny<Producto>()), Times.Once);
            Assert.Equal("Café americano", creado.Nombre); // quita espacios
            Assert.Equal(35m, creado.Precio);
            Assert.Equal(1, creado.CategoriaId);
            Assert.True(creado.Activo);
        }

        // Nombre vacío y precio fuera de rango
        [Theory]
        [InlineData("", 35, "El nombre del producto es obligatorio.")]
        [InlineData("Café", 0, "El precio debe ser mayor a 0 y no exceder 9999.99.")]
        [InlineData("Café", 10000, "El precio debe ser mayor a 0 y no exceder 9999.99.")]
        public async Task CreateProductoAsync_DatosInvalidos_LanzaArgumentException(string nombre, double precio, string mensaje)
        {
            var error = await Assert.ThrowsAsync<ArgumentException>(
                () => _servicio.CreateProductoAsync(Dto(nombre, (decimal)precio)));

            Assert.Equal(mensaje, error.Message);
            _productos.Verify(r => r.CreateProductoAsync(It.IsAny<Producto>()), Times.Never);
        }

        // Categoría inexistente o inactiva
        [Theory]
        [InlineData(false, "La categoría seleccionada no existe")]
        [InlineData(true, "La categoría seleccionada está inactiva")]
        public async Task CreateProductoAsync_CategoriaInvalida_LanzaArgumentException(bool existe, string mensaje)
        {
            _categorias.Setup(r => r.GetCategoriaByIdAsync(2))
                .ReturnsAsync(existe ? new Categoria { Id = 2, Nombre = "Postres", Activo = false } : null);

            var error = await Assert.ThrowsAsync<ArgumentException>(
                () => _servicio.CreateProductoAsync(Dto(idCategoria: 2)));

            Assert.Equal(mensaje, error.Message);
            _productos.Verify(r => r.CreateProductoAsync(It.IsAny<Producto>()), Times.Never);
        }

        // Actualizar con datos válidos
        [Fact]
        public async Task UpdateProductoAsync_DatosValidos_ActualizaCampos()
        {
            var existente = new Producto { Id = 5, Nombre = "Viejo", Precio = 10m, CategoriaId = 1, Activo = true };
            _productos.Setup(r => r.GetProductoByIdAsync(5)).ReturnsAsync(existente);

            var actualizado = await _servicio.UpdateProductoAsync(5, Dto(nombre: "Capuchino", precio: 55m));

            _productos.Verify(r => r.UpdateProductoAsync(existente), Times.Once);
            Assert.Equal("Capuchino", actualizado.Nombre);
            Assert.Equal(55m, actualizado.Precio);
        }

        // Actualizar un producto que no existe
        [Fact]
        public async Task UpdateProductoAsync_NoExiste_LanzaKeyNotFoundException()
        {
            _productos.Setup(r => r.GetProductoByIdAsync(99)).ReturnsAsync((Producto?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => _servicio.UpdateProductoAsync(99, Dto()));

            _productos.Verify(r => r.UpdateProductoAsync(It.IsAny<Producto>()), Times.Never);
        }

        // Desactivar: baja lógica, el producto queda inactivo
        [Fact]
        public async Task DesactivarProductoAsync_Existente_LoDejaInactivo()
        {
            var existente = new Producto { Id = 5, Nombre = "Capuchino", Precio = 55m, Activo = true };
            _productos.Setup(r => r.GetProductoByIdAsync(5)).ReturnsAsync(existente);

            var resultado = await _servicio.DesactivarProductoAsync(5);

            Assert.False(resultado.Activo);
            _productos.Verify(r => r.UpdateProductoAsync(It.Is<Producto>(p => p.Id == 5 && !p.Activo)), Times.Once);
        }

        // Desactivar un producto que no existe
        [Fact]
        public async Task DesactivarProductoAsync_NoExiste_LanzaKeyNotFoundException()
        {
            _productos.Setup(r => r.GetProductoByIdAsync(99)).ReturnsAsync((Producto?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => _servicio.DesactivarProductoAsync(99));
        }

        // ID inválido
        [Fact]
        public async Task GetProductoByIdAsync_IdInvalido_LanzaArgumentException()
        {
            await Assert.ThrowsAsync<ArgumentException>(() => _servicio.GetProductoByIdAsync(0));

            _productos.Verify(r => r.GetProductoByIdAsync(It.IsAny<int>()), Times.Never);
        }

        // La consulta pública usa el método público del repositorio (el que filtra activos)
        [Fact]
        public async Task GetProductosPublicosAsync_UsaConsultaPublicaDelRepositorio()
        {
            var lista = new List<Producto> { new() { Id = 1, Nombre = "Café", Activo = true } };
            _productos.Setup(r => r.GetProductosPublicosAsync()).ReturnsAsync(lista);

            var resultado = await _servicio.GetProductosPublicosAsync();

            Assert.Same(lista, resultado);
            _productos.Verify(r => r.GetProductosAdminAsync(), Times.Never);
        }
    }
}
