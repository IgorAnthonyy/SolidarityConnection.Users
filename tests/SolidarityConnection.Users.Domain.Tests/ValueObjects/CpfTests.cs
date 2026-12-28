using SolidarityConnection.Users.Domain.Exceptions;
using SolidarityConnection.Users.Domain.ValueObjects;

namespace SolidarityConnection.Users.Domain.Tests.ValueObjects;

public sealed class CpfTests
{
    [Theory]
    [InlineData("52998224725", "52998224725", "529.982.247-25")]
    [InlineData("529.982.247-25", "52998224725", "529.982.247-25")]
    [InlineData(" 111.444.777-35 ", "11144477735", "111.444.777-35")]
    public void Create_WithValidCpf_ShouldNormalizeAndFormat(string input, string expectedDigits, string expectedFormatted)
    {
        var cpf = Cpf.Create(input);

        Assert.Equal(expectedDigits, cpf.Value);
        Assert.Equal(expectedFormatted, cpf.Formatted);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("1234567890")]
    [InlineData("123456789012")]
    [InlineData("11111111111")]
    [InlineData("00000000000")]
    [InlineData("52998224724")]
    [InlineData("52998224715")]
    [InlineData("abc.def.ghi-jk")]
    public void Create_WithInvalidCpf_ShouldThrowDomainException(string invalidInput)
    {
        Assert.Throws<DomainException>(() => Cpf.Create(invalidInput));
    }

    [Fact]
    public void Equals_WithSameDigitsInDifferentFormats_ShouldBeEqual()
    {
        var cpf1 = Cpf.Create("52998224725");
        var cpf2 = Cpf.Create("529.982.247-25");

        Assert.Equal(cpf1, cpf2);
        Assert.True(cpf1 == cpf2);
    }
}
