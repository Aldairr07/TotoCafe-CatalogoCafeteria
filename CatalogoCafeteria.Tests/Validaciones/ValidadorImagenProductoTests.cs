using CatalogoCafeteria.Api.Validations;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace CatalogoCafeteria.Tests.Validaciones
{
    public class ValidadorImagenProductoTests
    {
        // Primeros bytes reales de cada formato
        private static readonly byte[] FirmaJpg =
            { 0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46, 0x49, 0x46, 0x00, 0x01 };

        private static readonly byte[] FirmaPng =
            { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D };

        private static readonly byte[] FirmaWebp =
            Encoding.ASCII.GetBytes("RIFF\0\0\0\0WEBP");

        // Crea un archivo en memoria como si se hubiera subido desde el formulario
        private static IFormFile CrearArchivo(byte[] contenido, string nombre, string tipo)
        {
            var stream = new MemoryStream(contenido);

            return new FormFile(stream, 0, contenido.Length, "archivo", nombre)
            {
                Headers = new HeaderDictionary(),
                ContentType = tipo
            };
        }

        [Fact]
        public async Task ValidarAsync_ArchivoNulo_Rechaza()
        {
            var resultado = await ValidadorImagenProducto.ValidarAsync(null);

            Assert.False(resultado.EsValida);
            Assert.Equal("Debes seleccionar una imagen.", resultado.Mensaje);
        }

        [Fact]
        public async Task ValidarAsync_ArchivoVacio_Rechaza()
        {
            var archivo = CrearArchivo(Array.Empty<byte>(), "foto.png", "image/png");

            var resultado = await ValidadorImagenProducto.ValidarAsync(archivo);

            Assert.False(resultado.EsValida);
            Assert.Equal("Debes seleccionar una imagen.", resultado.Mensaje);
        }

        [Fact]
        public async Task ValidarAsync_MasDe5MB_Rechaza()
        {
            var contenido = new byte[ValidadorImagenProducto.TamanoMaximoBytes + 1];
            FirmaPng.CopyTo(contenido, 0);
            var archivo = CrearArchivo(contenido, "grande.png", "image/png");

            var resultado = await ValidadorImagenProducto.ValidarAsync(archivo);

            Assert.False(resultado.EsValida);
            Assert.Equal("La imagen no puede superar los 5 MB.", resultado.Mensaje);
        }

        [Fact]
        public async Task ValidarAsync_Exactamente5MB_Acepta()
        {
            var contenido = new byte[ValidadorImagenProducto.TamanoMaximoBytes];
            FirmaPng.CopyTo(contenido, 0);
            var archivo = CrearArchivo(contenido, "limite.png", "image/png");

            var resultado = await ValidadorImagenProducto.ValidarAsync(archivo);

            Assert.True(resultado.EsValida);
        }

        [Theory]
        [InlineData("archivo.gif", "image/gif")]
        [InlineData("archivo.pdf", "application/pdf")]
        [InlineData("archivo", "image/png")]
        public async Task ValidarAsync_ExtensionNoPermitida_Rechaza(string nombre, string tipo)
        {
            var archivo = CrearArchivo(FirmaPng, nombre, tipo);

            var resultado = await ValidadorImagenProducto.ValidarAsync(archivo);

            Assert.False(resultado.EsValida);
            Assert.Equal("Formato no permitido. Utiliza JPG, PNG o WebP.", resultado.Mensaje);
        }

        [Theory]
        [InlineData("foto.png", "image/jpeg")]
        [InlineData("foto.jpg", "image/png")]
        public async Task ValidarAsync_TipoMimeNoCoincide_Rechaza(string nombre, string tipo)
        {
            var archivo = CrearArchivo(FirmaPng, nombre, tipo);

            var resultado = await ValidadorImagenProducto.ValidarAsync(archivo);

            Assert.False(resultado.EsValida);
            Assert.Equal("Formato no permitido. Utiliza JPG, PNG o WebP.", resultado.Mensaje);
        }

        [Fact]
        public async Task ValidarAsync_ContenidoNoEsImagen_Rechaza()
        {
            var contenido = Encoding.UTF8.GetBytes("esto no es una imagen");
            var archivo = CrearArchivo(contenido, "falsa.png", "image/png");

            var resultado = await ValidadorImagenProducto.ValidarAsync(archivo);

            Assert.False(resultado.EsValida);
            Assert.Equal("El contenido no corresponde a una imagen válida.", resultado.Mensaje);
        }

        [Theory]
        [InlineData("foto.jpg")]
        [InlineData("foto.jpeg")]
        [InlineData("FOTO.JPG")]
        public async Task ValidarAsync_JpgValido_Acepta(string nombre)
        {
            var archivo = CrearArchivo(FirmaJpg, nombre, "image/jpeg");

            var resultado = await ValidadorImagenProducto.ValidarAsync(archivo);

            Assert.True(resultado.EsValida);
            Assert.Equal(Path.GetExtension(nombre).ToLowerInvariant(), resultado.Extension);
        }

        [Fact]
        public async Task ValidarAsync_PngValido_Acepta()
        {
            var archivo = CrearArchivo(FirmaPng, "foto.png", "image/png");

            var resultado = await ValidadorImagenProducto.ValidarAsync(archivo);

            Assert.True(resultado.EsValida);
            Assert.Equal(".png", resultado.Extension);
        }

        [Fact]
        public async Task ValidarAsync_WebpValido_Acepta()
        {
            var archivo = CrearArchivo(FirmaWebp, "foto.webp", "image/webp");

            var resultado = await ValidadorImagenProducto.ValidarAsync(archivo);

            Assert.True(resultado.EsValida);
            Assert.Equal(".webp", resultado.Extension);
        }
    }
}
