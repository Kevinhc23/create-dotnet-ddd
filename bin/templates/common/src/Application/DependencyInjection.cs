using __CODE__.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace __CODE__.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services) =>
        services.AddScoped<IProductService, ProductService>();
}
