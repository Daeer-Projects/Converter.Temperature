using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Réaumur;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToRéaumurTests;

public class FromKelvin
{
    [Theory]
    [InlineData(short.MinValue, -26433)]
    [InlineData(-100, -299)]
    [InlineData(0, -219)]
    [InlineData(100, -139)]
    [InlineData(short.MaxValue, 25995)]
    public void Test_short_extension_from_kelvin_to_réaumur_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromKelvin()
            .ToRéaumur();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -26433)]
    [InlineData(-100, -299)]
    [InlineData(0, -219)]
    [InlineData(100, -139)]
    [InlineData(short.MaxValue, 25995)]
    public void Test_short_extension_generic_from_kelvin_to_réaumur_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Kelvin>()
            .To<Réaumur>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
