using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Kelvin;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToKelvinTests;

public class FromFahrenheit
{
    [Theory]
    [InlineData(short.MinValue, -17949)]
    [InlineData(-100, 200)]
    [InlineData(0, 255)]
    [InlineData(100, 311)]
    [InlineData(short.MaxValue, 18459)]
    public void Test_short_extension_from_fahrenheit_to_kelvin_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromFahrenheit()
            .ToKelvin();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -17949)]
    [InlineData(-100, 200)]
    [InlineData(0, 255)]
    [InlineData(100, 311)]
    [InlineData(short.MaxValue, 18459)]
    public void Test_short_extension_generic_from_fahrenheit_to_kelvin_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Fahrenheit>()
            .To<Kelvin>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
