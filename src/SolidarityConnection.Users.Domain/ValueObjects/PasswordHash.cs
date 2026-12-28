using SolidarityConnection.Users.Domain.Exceptions;

namespace SolidarityConnection.Users.Domain.ValueObjects;

public sealed record PasswordHash
{
    public string Value { get; }

    private PasswordHash(string value) => Value = value;

    public static PasswordHash Create(string? hash)
    {
        if (string.IsNullOrWhiteSpace(hash))
            throw new DomainException("Hash de senha é obrigatório.");

        return new PasswordHash(hash);
    }

    public override string ToString() => "[REDACTED]";
}
