namespace CatalogoCafeteria.Api.Validations
{
    public static class ValidadorImagenProducto
    {
        public const long TamanoMaximoBytes = 5 * 1024 * 1024;

        private static readonly Dictionary<string, string> FormatosPermitidos = new()
        {
            { ".jpg", "image/jpeg" },
            { ".jpeg", "image/jpeg" },
            { ".png", "image/png" },
            { ".webp", "image/webp" }
        };

        public static async Task<ResultadoValidacionImagen> ValidarAsync(IFormFile? archivo)
        {
            if (archivo == null || archivo.Length == 0)
            {
                return ResultadoValidacionImagen.Error(
                    "Debes seleccionar una imagen.",
                    "archivo nulo o vacío.");
            }

            if (archivo.Length > TamanoMaximoBytes)
            {
                return ResultadoValidacionImagen.Error(
                    "La imagen no puede superar los 5 MB.",
                    $"tamaño {archivo.Length} bytes supera el máximo de {TamanoMaximoBytes} bytes.");
            }

            var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();

            if (!FormatosPermitidos.TryGetValue(extension, out var mimeEsperado) ||
                !string.Equals(archivo.ContentType, mimeEsperado, StringComparison.OrdinalIgnoreCase))
            {
                return ResultadoValidacionImagen.Error(
                    "Formato no permitido. Utiliza JPG, PNG o WebP.",
                    $"formato no permitido (extensión '{extension}', ContentType '{archivo.ContentType}').");
            }

            // Revisa los primeros bytes para confirmar que el contenido sí es una imagen
            var encabezado = new byte[12];
            int bytesLeidos;

            await using (var stream = archivo.OpenReadStream())
            {
                bytesLeidos = await stream.ReadAsync(encabezado.AsMemory());
            }

            if (!TieneFirmaValida(extension, encabezado, bytesLeidos))
            {
                return ResultadoValidacionImagen.Error(
                    "El contenido no corresponde a una imagen válida.",
                    $"el contenido binario no corresponde a la extensión '{extension}'.");
            }

            return ResultadoValidacionImagen.Correcto(extension);
        }

        private static bool TieneFirmaValida(string extension, byte[] encabezado, int bytesLeidos)
        {
            return extension switch
            {
                ".jpg" or ".jpeg" =>
                    bytesLeidos >= 3 &&
                    encabezado[0] == 0xFF &&
                    encabezado[1] == 0xD8 &&
                    encabezado[2] == 0xFF,

                ".png" =>
                    bytesLeidos >= 8 &&
                    encabezado[0] == 0x89 &&
                    encabezado[1] == 0x50 &&
                    encabezado[2] == 0x4E &&
                    encabezado[3] == 0x47 &&
                    encabezado[4] == 0x0D &&
                    encabezado[5] == 0x0A &&
                    encabezado[6] == 0x1A &&
                    encabezado[7] == 0x0A,

                ".webp" =>
                    bytesLeidos >= 12 &&
                    encabezado[0] == (byte)'R' &&
                    encabezado[1] == (byte)'I' &&
                    encabezado[2] == (byte)'F' &&
                    encabezado[3] == (byte)'F' &&
                    encabezado[8] == (byte)'W' &&
                    encabezado[9] == (byte)'E' &&
                    encabezado[10] == (byte)'B' &&
                    encabezado[11] == (byte)'P',

                _ => false
            };
        }
    }

    public class ResultadoValidacionImagen
    {
        public bool EsValida { get; private init; }

        // Mensaje para el usuario
        public string? Mensaje { get; private init; }

        // Detalle técnico para el log
        public string? Detalle { get; private init; }

        public string Extension { get; private init; } = string.Empty;

        public static ResultadoValidacionImagen Correcto(string extension) =>
            new() { EsValida = true, Extension = extension };

        public static ResultadoValidacionImagen Error(string mensaje, string detalle) =>
            new() { EsValida = false, Mensaje = mensaje, Detalle = detalle };
    }
}

