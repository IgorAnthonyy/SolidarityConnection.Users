using System.Text.RegularExpressions;
using SolidarityConnection.Users.Domain.Exceptions;

namespace SolidarityConnection.Users.Domain.ValueObjects;

public sealed partial record Cpf
{
    public string Value { get; }

    public string Formatted => $"{Value[..3]}.{Value[3..6]}.{Value[6..9]}-{Value[9..11]}";

    private Cpf(string digits) => Value = digits;

    public static Cpf Create(string? rawCpf)
    {
        if (string.IsNullOrWhiteSpace(rawCpf))
            throw new DomainException("CPF é obrigatório.");

        var digits = NonDigitsRegex().Replace(rawCpf.Trim(), string.Empty);

        if (digits.Length != 11)
            throw new DomainException("CPF deve conter 11 dígitos numéricos.");

        if (digits.Distinct().Count() == 1)
            throw new DomainException("CPF inválido.");

        if (!HasValidCheckDigits(digits))
            throw new DomainException("CPF inválido.");

        return new Cpf(digits);
    }

    private static bool HasValidCheckDigits(string digits)
    {
        var firstDigit = CalculateCheckDigit(digits, 9, 10);
        if (digits[9] - '0' != firstDigit)
            return false;

        var secondDigit = CalculateCheckDigit(digits, 10, 11);
        return digits[10] - '0' == secondDigit;
    }

    private static int CalculateCheckDigit(string digits, int length, int startWeight)
    {
        var sum = 0;
        for (var i = 0; i < length; i++)
            sum += (digits[i] - '0') * (startWeight - i);

        var remainder = sum % 11;
        return remainder < 2 ? 0 : 11 - remainder;
    }

    public override string ToString() => Value;

    [GeneratedRegex(@"\D")]
    private static partial Regex NonDigitsRegex();
}
