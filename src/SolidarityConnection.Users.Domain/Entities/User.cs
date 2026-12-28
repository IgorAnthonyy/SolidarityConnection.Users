using SolidarityConnection.Users.Domain.Enums;
using SolidarityConnection.Users.Domain.Exceptions;
using SolidarityConnection.Users.Domain.ValueObjects;

namespace SolidarityConnection.Users.Domain.Entities;

public sealed class User
{
    public Guid Id { get; private set; }
    public FullName FullName { get; private set; } = null!;
    public Email Email { get; private set; } = null!;
    public Cpf Cpf { get; private set; } = null!;
    public PasswordHash PasswordHash { get; private set; } = null!;
    public UserRole Role { get; private set; }
    public string KeycloakUserId { get; private set; } = null!;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    private User() { }

    private User(
        Guid id,
        FullName fullName,
        Email email,
        Cpf cpf,
        PasswordHash passwordHash,
        UserRole role,
        string keycloakUserId,
        DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(keycloakUserId))
            throw new DomainException("Identificador do Keycloak é obrigatório.");

        Id = id;
        FullName = fullName;
        Email = email;
        Cpf = cpf;
        PasswordHash = passwordHash;
        Role = role;
        KeycloakUserId = keycloakUserId.Trim();
        CreatedAt = createdAt;
    }

    public static User CreateDonor(
        FullName fullName,
        Email email,
        Cpf cpf,
        PasswordHash passwordHash,
        string keycloakUserId) =>
        new(Guid.NewGuid(), fullName, email, cpf, passwordHash, UserRole.Doador, keycloakUserId, DateTimeOffset.UtcNow);

    public static User CreateManager(
        FullName fullName,
        Email email,
        Cpf cpf,
        PasswordHash passwordHash,
        string keycloakUserId) =>
        new(Guid.NewGuid(), fullName, email, cpf, passwordHash, UserRole.GestorONG, keycloakUserId, DateTimeOffset.UtcNow);
}
