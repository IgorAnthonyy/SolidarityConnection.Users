using SolidarityConnection.Users.Domain.Exceptions;
using SolidarityConnection.Users.Domain.ValueObjects;

namespace SolidarityConnection.Users.Domain.Tests.ValueObjects;

public sealed class FullNameTests
{
    [Fact]
    public void Create_WithValidName_ShouldTrimWhitespace()
    {
        var name = FullName.Create("  Maria da Silva  ");

        Assert.Equal("Maria da Silva", name.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Jo")]
    public void Create_WithTooShortOrEmptyName_ShouldThrowDomainException(string invalidInput)
    {
        Assert.Throws<DomainException>(() => FullName.Create(invalidInput));
    }

    [Fact]
    public void Create_WithNameLongerThan150Chars_ShouldThrowDomainException()
    {
        var longName = new string('a', 151);

        Assert.Throws<DomainException>(() => FullName.Create(longName));
    }
}
