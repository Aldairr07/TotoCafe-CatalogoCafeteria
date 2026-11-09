using CatalogoCafeteria.Shared.DTOs;
using System.Net;
using System.Net.Http.Json;

namespace CatalogoCafeteria.Services
{
    public class CatalogoService
    {
        private readonly HttpClient _httpClient;

        public CatalogoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<ProductoDto>> ObtenerProductosAsync()
        {
            var productos = await _httpClient
                .GetFromJsonAsync<List<ProductoDto>>("api/Productos");

            return productos ?? new List<ProductoDto>();
        }

        public async Task<List<CategoriaDto>> ObtenerCategoriasAsync()
        {
            var categorias = await _httpClient
                .GetFromJsonAsync<List<CategoriaDto>>("api/Categorias");

            return categorias ?? new List<CategoriaDto>();
        }

        public async Task<ProductoDto?> ObtenerProductoPorIdAsync(int id)
        {
            var response = await _httpClient.GetAsync(
                $"api/Productos/publico/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<ProductoDto>();
        }
    }
}