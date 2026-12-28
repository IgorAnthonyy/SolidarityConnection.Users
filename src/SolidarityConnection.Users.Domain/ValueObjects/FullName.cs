using SolidarityConnection.Users.Domain.Exceptions;

namespace SolidarityConnection.Users.Domain.ValueObjects;

public sealed record FullName
{
    public const int MinLength = 3;
    public const int MaxLength = 150;

    public string Value { get; }

    private FullName(string value) => Value = value;

    public static FullName Create(string? rawName)
    {
        if (string.IsNullOrWhiteSpace(rawName))
            throw new DomainException("Nome completo é obrigatório.");

        var normalized = rawName.Trim();

        if (normalized.Length < MinLength)
            throw new DomainException($"Nome completo deve ter pelo menos {MinLength} caracteres.");

        if (normalized.Length > MaxLength)
            throw new DomainException($"Nome completo deve ter no máximo {MaxLength} caracteres.");

        return new FullName(normalized);
    }

    public override string ToString() => Value;
}
