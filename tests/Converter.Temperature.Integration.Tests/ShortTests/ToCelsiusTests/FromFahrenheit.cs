using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Celsius;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToCelsiusTests;

public class FromFahrenheit
{
    [Theory]
    [InlineData(short.MinValue, -18222)]
    [InlineData(-100, -73)]
    [InlineData(0, -18)]
    [InlineData(100, 38)]
    [InlineData(short.MaxValue, 18186)]
    public void Test_short_extension_from_fahrenheit_to_celsius_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromFahrenheit()
            .ToCelsius();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -18222)]
    [InlineData(-100, -73)]
    [InlineData(0, -18)]
    [InlineData(100, 38)]
    [InlineData(short.MaxValue, 18186)]
    public void Test_short_extension_generic_from_fahrenheit_to_celsius_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Fahrenheit>()
            .To<Celsius>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
