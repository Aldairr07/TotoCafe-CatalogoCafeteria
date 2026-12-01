using CatalogoCafeteria.Api.Contracts.Repositories;
using CatalogoCafeteria.Api.Models;
using CatalogoCafeteria.Api.Services;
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
    }
}
