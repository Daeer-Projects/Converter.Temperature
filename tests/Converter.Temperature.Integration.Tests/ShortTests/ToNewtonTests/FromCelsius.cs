using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Newton;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToNewtonTests;

public class FromCelsius
{
    [Theory]
    [InlineData(short.MinValue, -10813)]
    [InlineData(-100, -33)]
    [InlineData(-50, -17)]
    [InlineData(0, 0)]
    [InlineData(50, 17)]
    [InlineData(100, 33)]
    [InlineData(short.MaxValue, 10813)]
    public void Test_short_extension_from_celsius_to_newton_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromCelsius()
            .ToNewton();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -10813)]
    [InlineData(-100, -33)]
    [InlineData(-50, -17)]
    [InlineData(0, 0)]
    [InlineData(50, 17)]
    [InlineData(100, 33)]
    [InlineData(short.MaxValue, 10813)]
    public void Test_short_extension_generic_from_celsius_to_newton_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Celsius>()
            .To<Newton>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
