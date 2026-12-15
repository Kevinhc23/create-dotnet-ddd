using __CODE__.Domain.Repositories;
using __CODE__.Infrastructure.Persistence;
using __CODE__.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace __CODE__.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database");
        // Se registra siempre para que funcionen las herramientas de migraciones.
        services.AddDbContext<AppDbContext>(options => options.__USE_PROVIDER__(connectionString));

        if (bool.TryParse(configuration["Persistence:UseInMemory"], out var useInMemory) && useInMemory)
            return services.AddSingleton<IProductRepository, InMemoryProductRepository>();

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Falta la cadena de conexión 'ConnectionStrings:Database'.");
        return services.AddScoped<IProductRepository, EfProductRepository>();
    }

    public static async Task InitializeInfrastructureAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        if (scope.ServiceProvider.GetRequiredService<IProductRepository>() is EfProductRepository)
            await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    }
}
