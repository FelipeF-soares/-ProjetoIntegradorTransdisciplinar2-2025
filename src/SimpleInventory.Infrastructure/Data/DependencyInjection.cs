using Microsoft.Extensions.DependencyInjection;
using SimpleInventory.Domain.Interfaces;
using SimpleInventory.Infrastructure.Repositories;

namespace SimpleInventory.Infrastructure.Data;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<>), typeof(RepositoryBase<>));
        services.AddScoped<ProductRepository>();
        return services;
    }
}
