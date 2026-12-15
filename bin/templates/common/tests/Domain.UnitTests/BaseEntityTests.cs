using __CODE__.Domain.Common;
using Xunit;

namespace __CODE__.Domain.UnitTests;

public class BaseEntityTests
{
    private sealed class Sample : BaseEntity { }

    [Fact]
    public void NewEntity_HasIdentityAndCreationDate()
    {
        var entity = new Sample();
        Assert.NotEqual(Guid.Empty, entity.Id);
        Assert.NotEqual(default, entity.CreatedAt);
        Assert.Null(entity.UpdatedAt);
    }
}
