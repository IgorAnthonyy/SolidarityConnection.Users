using System.Text.RegularExpressions;
using SolidarityConnection.Users.Domain.Exceptions;

namespace SolidarityConnection.Users.Domain.ValueObjects;

public sealed partial record Email
{
    public string Value { get; }

    private Email(string normalized) => Value = normalized;

    public static Email Create(string? rawEmail)
    {
        if (string.IsNullOrWhiteSpace(rawEmail))
            throw new DomainException("E-mail é obrigatório.");

        var normalized = rawEmail.Trim().ToLowerInvariant();

        if (normalized.Length > 254 || !EmailRegex().IsMatch(normalized))
            throw new DomainException("Formato de e-mail inválido.");

        return new Email(normalized);
    }

    public override string ToString() => Value;

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.CultureInvariant)]
    private static partial Regex EmailRegex();
}
