using __CODE__.Domain.Repositories;
using __CODE__.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace __CODE__.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services.AddSingleton<IProductRepository, InMemoryProductRepository>();

    public static Task InitializeInfrastructureAsync(this IServiceProvider services) => Task.CompletedTask;
}
