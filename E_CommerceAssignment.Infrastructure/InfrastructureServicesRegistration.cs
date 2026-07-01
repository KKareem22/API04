
using E_Commerce.Domain.Contracts;
using E_CommerceAssignment.Domain.Contracts;
using E_CommerceAssignment.Infrastructure.Data;
using E_CommerceAssignment.Infrastructure.DataSeeding;
using E_CommerceAssignment.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace E_CommerceAssignment.Infrastructure
{
    public static class InfrastructureServicesRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")); 
            });
             services.AddKeyedScoped<IDataSeeder, CatalogDataSeeder>("Catalog");
             services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;
        }
    }
}
