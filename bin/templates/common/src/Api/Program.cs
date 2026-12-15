using __CODE__.Api.Endpoints;
using __CODE__.Api.Extensions;
using __CODE__.Application;
using __CODE__.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApiServices();

var app = builder.Build();
app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.UseApiDocumentation();
    await app.Services.InitializeInfrastructureAsync();
}
app.MapHealthChecks("/health");
app.MapProductEndpoints();
app.Run();

public partial class Program { }
