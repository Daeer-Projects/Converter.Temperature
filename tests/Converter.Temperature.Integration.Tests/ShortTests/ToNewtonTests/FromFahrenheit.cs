using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Newton;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToNewtonTests;

public class FromFahrenheit
{
    [Theory]
    [InlineData(short.MinValue, -6013)]
    [InlineData(-100, -24)]
    [InlineData(-58, -17)]
    [InlineData(0, -6)]
    [InlineData(2, -6)]
    [InlineData(100, 12)]
    [InlineData(short.MaxValue, 6001)]
    public void Test_short_extension_from_fahrenheit_to_newton_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromFahrenheit()
            .ToNewton();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -6013)]
    [InlineData(-100, -24)]
    [InlineData(-58, -17)]
    [InlineData(0, -6)]
    [InlineData(2, -6)]
    [InlineData(100, 12)]
    [InlineData(short.MaxValue, 6001)]
    public void Test_short_extension_generic_from_fahrenheit_to_newton_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Fahrenheit>()
            .To<Newton>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
