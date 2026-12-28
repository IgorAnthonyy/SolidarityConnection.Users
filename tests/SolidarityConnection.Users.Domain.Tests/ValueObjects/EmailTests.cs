using SolidarityConnection.Users.Domain.Exceptions;
using SolidarityConnection.Users.Domain.ValueObjects;

namespace SolidarityConnection.Users.Domain.Tests.ValueObjects;

public sealed class EmailTests
{
    [Theory]
    [InlineData("Maria.Silva@Example.COM", "maria.silva@example.com")]
    [InlineData("  doador@ong.org.br  ", "doador@ong.org.br")]
    public void Create_WithValidEmail_ShouldNormalizeLowercase(string input, string expected)
    {
        var email = Email.Create(input);

        Assert.Equal(expected, email.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("sem-arroba.com")]
    [InlineData("usuario@")]
    [InlineData("@dominio.com")]
    [InlineData("usuario@dominio")]
    [InlineData("usuario com espaco@dominio.com")]
    public void Create_WithInvalidEmail_ShouldThrowDomainException(string invalidInput)
    {
        Assert.Throws<DomainException>(() => Email.Create(invalidInput));
    }

    [Fact]
    public void Equals_WithDifferentCasing_ShouldBeEqual()
    {
        var email1 = Email.Create("Igor@FIAP.com.br");
        var email2 = Email.Create("igor@fiap.com.br");

        Assert.Equal(email1, email2);
    }
}
