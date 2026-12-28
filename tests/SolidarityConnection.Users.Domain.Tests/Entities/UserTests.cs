using SolidarityConnection.Users.Domain.Entities;
using SolidarityConnection.Users.Domain.Enums;
using SolidarityConnection.Users.Domain.Exceptions;
using SolidarityConnection.Users.Domain.ValueObjects;

namespace SolidarityConnection.Users.Domain.Tests.Entities;

public sealed class UserTests
{
    [Fact]
    public void CreateDonor_WithValidData_ShouldCreateDonorUser()
    {
        var fullName = FullName.Create("Ana Souza");
        var email = Email.Create("ana@example.com");
        var cpf = Cpf.Create("529.982.247-25");
        var passwordHash = PasswordHash.Create("$2a$11$abcdefghijklmnopqrstuv123456789012345678901234567890");

        var user = User.CreateDonor(fullName, email, cpf, passwordHash, "kc-user-123");

        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal(fullName, user.FullName);
        Assert.Equal(email, user.Email);
        Assert.Equal(cpf, user.Cpf);
        Assert.Equal(passwordHash, user.PasswordHash);
        Assert.Equal(UserRole.Doador, user.Role);
        Assert.Equal("kc-user-123", user.KeycloakUserId);
        Assert.True(user.CreatedAt <= DateTimeOffset.UtcNow);
    }

    [Fact]
    public void CreateManager_WithValidData_ShouldCreateGestorOngUser()
    {
        var user = User.CreateManager(
            FullName.Create("Carlos Gestor"),
            Email.Create("gestor@ong.org"),
            Cpf.Create("11144477735"),
            PasswordHash.Create("$2a$11$abcdefghijklmnopqrstuv123456789012345678901234567890"),
            "kc-manager-1");

        Assert.Equal(UserRole.GestorONG, user.Role);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateDonor_WithEmptyKeycloakId_ShouldThrowDomainException(string invalidKeycloakId)
    {
        Assert.Throws<DomainException>(() => User.CreateDonor(
            FullName.Create("Ana Souza"),
            Email.Create("ana@example.com"),
            Cpf.Create("52998224725"),
            PasswordHash.Create("$2a$11$validhashvalue"),
            invalidKeycloakId));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void PasswordHash_WithEmptyValue_ShouldThrowDomainException(string invalidHash)
    {
        Assert.Throws<DomainException>(() => PasswordHash.Create(invalidHash));
    }
}
