using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Celsius;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToCelsiusTests;

public class FromDelisle
{
    [Theory]
    [InlineData(short.MinValue, 21945)]
    [InlineData(-100, 167)]
    [InlineData(0, 100)]
    [InlineData(100, 33)]
    [InlineData(short.MaxValue, -21745)]
    public void Test_short_extension_from_delisle_to_celsius_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromDelisle()
            .ToCelsius();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, 21945)]
    [InlineData(-100, 167)]
    [InlineData(0, 100)]
    [InlineData(100, 33)]
    [InlineData(short.MaxValue, -21745)]
    public void Test_short_extension_generic_from_delisle_to_celsius_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Delisle>()
            .To<Celsius>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
