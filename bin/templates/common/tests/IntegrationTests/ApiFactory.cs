using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace __CODE__.IntegrationTests;

// Las pruebas siempre corren en memoria, sin base de datos.
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseSetting("Persistence:UseInMemory", "true");
}
