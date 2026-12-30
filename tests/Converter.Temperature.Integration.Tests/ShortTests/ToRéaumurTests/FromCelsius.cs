using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Réaumur;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToRéaumurTests;

public class FromCelsius
{
    [Theory]
    [InlineData(short.MinValue, -26214)]
    [InlineData(-100, -80)]
    [InlineData(0, 0)]
    [InlineData(100, 80)]
    [InlineData(short.MaxValue, 26214)]
    public void Test_short_extension_from_celsius_to_réaumur_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromCelsius()
            .ToRéaumur();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -26214)]
    [InlineData(-100, -80)]
    [InlineData(0, 0)]
    [InlineData(100, 80)]
    [InlineData(short.MaxValue, 26214)]
    public void Test_short_extension_generic_from_celsius_to_réaumur_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Celsius>()
            .To<Réaumur>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
