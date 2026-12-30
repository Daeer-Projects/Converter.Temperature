using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Newton;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToNewtonTests;

public class FromKelvin
{
    [Theory]
    [InlineData(short.MinValue, -10904)]
    [InlineData(-100, -123)]
    [InlineData(0, -90)]
    [InlineData(100, -57)]
    [InlineData(short.MaxValue, 10723)]
    public void Test_short_extension_from_kelvin_to_newton_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromKelvin()
            .ToNewton();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -10904)]
    [InlineData(-100, -123)]
    [InlineData(0, -90)]
    [InlineData(100, -57)]
    [InlineData(short.MaxValue, 10723)]
    public void Test_short_extension_generic_from_kelvin_to_newton_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Kelvin>()
            .To<Newton>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
