using E_CommerceAssignment.Domain.Contracts;

namespace E_CommerceAssignment.API.Extension
{
    public static class WebApplicationExtension
    {
        public static async Task<WebApplication> SeedAndMigrateAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var seed = scope.ServiceProvider.GetKeyedService<IDataSeeder>("Catalog");
            await seed.SeedDataAsync();
            return app;
        }
    }
}
