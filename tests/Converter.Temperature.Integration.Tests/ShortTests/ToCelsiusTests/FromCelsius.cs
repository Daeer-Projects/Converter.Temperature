using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Celsius;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToCelsiusTests;

public class FromCelsius
{
    [Theory]
    [InlineData(short.MinValue, short.MinValue)]
    [InlineData(-100, -100)]
    [InlineData(0, 0)]
    [InlineData(100, 100)]
    [InlineData(short.MaxValue, short.MaxValue)]
    public void Test_short_extension_from_celsius_to_celsius_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromCelsius()
            .ToCelsius();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, short.MinValue)]
    [InlineData(-100, -100)]
    [InlineData(0, 0)]
    [InlineData(100, 100)]
    [InlineData(short.MaxValue, short.MaxValue)]
    public void Test_short_extension_generic_from_celsius_to_celsius_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Celsius>()
            .To<Celsius>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
