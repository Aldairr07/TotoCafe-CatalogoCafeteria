
using Microsoft.Extensions.Configuration;

namespace CatalogoCafeteria.Api.Data
{
    public interface IIdentitySeeder
    {
        Task SeedAsync(
            IServiceProvider services,
            IConfiguration configuration);
    }
}
