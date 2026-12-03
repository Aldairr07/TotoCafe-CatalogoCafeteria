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
    public class CategoriaServiceTests
    {
        private readonly Mock<ICategoriaRepository> _repositorio = new();
        private readonly CategoriaService _servicio;

        public CategoriaServiceTests()
        {
            _servicio = new CategoriaService(_repositorio.Object, NullLogger<CategoriaService>.Instance);

            // Por defecto, ningún nombre está repetido
            _repositorio.Setup(r => r.ExisteNombreAsync(It.IsAny<string>(), It.IsAny<int?>()))
                .ReturnsAsync(false);

            // El repositorio devuelve la misma categoría que recibe
            _repositorio.Setup(r => r.CrearCategoriaAsync(It.IsAny<Categoria>()))
                .ReturnsAsync((Categoria c) => c);
            _repositorio.Setup(r => r.ActualizarCategoriaAsync(It.IsAny<Categoria>()))
                .ReturnsAsync((Categoria c) => c);
        }

        private static CategoriaDto Dto(string nombre = "Postres", int orden = 3) =>
            new() { Nombre = nombre, Orden = orden };

        // Crear con datos válidos
        [Fact]
        public async Task CrearCategoriaAsync_DatosValidos_CreaCategoriaActiva()
        {
            var creada = await _servicio.CrearCategoriaAsync(Dto(nombre: "  Postres  "));

            _repositorio.Verify(r => r.CrearCategoriaAsync(It.IsAny<Categoria>()), Times.Once);
            Assert.Equal("Postres", creada.Nombre); // quita espacios
            Assert.Equal(3, creada.Orden);
            Assert.True(creada.Activo);
        }

        // Nombre repetido
        [Fact]
        public async Task CrearCategoriaAsync_NombreRepetido_LanzaInvalidOperationException()
        {
            _repositorio.Setup(r => r.ExisteNombreAsync("Postres", It.IsAny<int?>())).ReturnsAsync(true);

            var error = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _servicio.CrearCategoriaAsync(Dto()));

            Assert.Equal("Ya existe una categoría con ese nombre.", error.Message);
            _repositorio.Verify(r => r.CrearCategoriaAsync(It.IsAny<Categoria>()), Times.Never);
        }

        // Nombre vacío y orden fuera de rango
        [Theory]
        [InlineData("", 1, "El nombre es obligatorio.")]
        [InlineData("Postres", -1, "El orden debe estar entre 0 y 9999.")]
        [InlineData("Postres", 10000, "El orden debe estar entre 0 y 9999.")]
        public async Task CrearCategoriaAsync_DatosInvalidos_LanzaArgumentException(string nombre, int orden, string mensaje)
        {
            var error = await Assert.ThrowsAsync<ArgumentException>(
                () => _servicio.CrearCategoriaAsync(Dto(nombre, orden)));

            Assert.Equal(mensaje, error.Message);
            _repositorio.Verify(r => r.CrearCategoriaAsync(It.IsAny<Categoria>()), Times.Never);
        }

        // Actualizar con datos válidos
        [Fact]
        public async Task ActualizarCategoriaAsync_DatosValidos_ActualizaCampos()
        {
            var existente = new Categoria { Id = 3, Nombre = "Postre", Orden = 1, Activo = true };
            _repositorio.Setup(r => r.GetCategoriaByIdAsync(3)).ReturnsAsync(existente);

            var actualizada = await _servicio.ActualizarCategoriaAsync(3, Dto(nombre: "Postres", orden: 4));

            _repositorio.Verify(r => r.ActualizarCategoriaAsync(existente), Times.Once);
            Assert.Equal("Postres", actualizada.Nombre);
            Assert.Equal(4, actualizada.Orden);
            Assert.True(actualizada.Activo); // actualizar no cambia el estado
        }

        // Actualizar con el nombre de otra categoría (se excluye a sí misma al buscar)
        [Fact]
        public async Task ActualizarCategoriaAsync_NombreDeOtraCategoria_LanzaInvalidOperationException()
        {
            _repositorio.Setup(r => r.GetCategoriaByIdAsync(3))
                .ReturnsAsync(new Categoria { Id = 3, Nombre = "Postre", Activo = true });
            _repositorio.Setup(r => r.ExisteNombreAsync("Bebidas", 3)).ReturnsAsync(true);

            var error = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _servicio.ActualizarCategoriaAsync(3, Dto(nombre: "Bebidas")));

            Assert.Equal("Ya existe otra categoría con ese nombre.", error.Message);
            _repositorio.Verify(r => r.ActualizarCategoriaAsync(It.IsAny<Categoria>()), Times.Never);
        }

        // Actualizar una categoría que no existe
        [Fact]
        public async Task ActualizarCategoriaAsync_NoExiste_LanzaKeyNotFoundException()
        {
            _repositorio.Setup(r => r.GetCategoriaByIdAsync(99)).ReturnsAsync((Categoria?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => _servicio.ActualizarCategoriaAsync(99, Dto()));
        }

        // Desactivar: baja lógica, la categoría queda inactiva
        [Fact]
        public async Task DesactivarCategoriaAsync_Existente_LaDejaInactiva()
        {
            _repositorio.Setup(r => r.GetCategoriaByIdAsync(3))
                .ReturnsAsync(new Categoria { Id = 3, Nombre = "Postres", Activo = true });

            var resultado = await _servicio.DesactivarCategoriaAsync(3);

            Assert.False(resultado.Activo);
            _repositorio.Verify(r => r.ActualizarCategoriaAsync(It.Is<Categoria>(c => c.Id == 3 && !c.Activo)), Times.Once);
        }

        // Desactivar una categoría que no existe
        [Fact]
        public async Task DesactivarCategoriaAsync_NoExiste_LanzaKeyNotFoundException()
        {
            _repositorio.Setup(r => r.GetCategoriaByIdAsync(99)).ReturnsAsync((Categoria?)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => _servicio.DesactivarCategoriaAsync(99));
        }

        // La consulta pública usa el método público del repositorio (el que filtra activas)
        [Fact]
        public async Task GetCategoriasPublicasAsync_UsaConsultaPublicaDelRepositorio()
        {
            var lista = new List<Categoria> { new() { Id = 1, Nombre = "Bebidas", Activo = true } };
            _repositorio.Setup(r => r.GetCategoriasPublicasAsync()).ReturnsAsync(lista);

            var resultado = await _servicio.GetCategoriasPublicasAsync();

            Assert.Same(lista, resultado);
            _repositorio.Verify(r => r.GetCategoriasAdminAsync(), Times.Never);
        }
    }
}
