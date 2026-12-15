using __CODE__.Application.Services;
using __CODE__.Domain.Common;
using Xunit;

namespace __CODE__.ArchitectureTests;

public class DependencyTests
{
    [Fact]
    public void Domain_DoesNotReferenceOuterLayers()
    {
        var references = typeof(BaseEntity).Assembly.GetReferencedAssemblies();
        Assert.DoesNotContain(references, r => r.Name is "__CODE__.Application" or "__CODE__.Infrastructure" or "__CODE__.Api");
    }

    [Fact]
    public void Application_DoesNotReferenceInfrastructureOrApi()
    {
        var references = typeof(ProductService).Assembly.GetReferencedAssemblies();
        Assert.DoesNotContain(references, r => r.Name is "__CODE__.Infrastructure" or "__CODE__.Api");
    }
}
