using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Réaumur;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToRéaumurTests;

public class FromFahrenheit
{
    [Theory]
    [InlineData(short.MinValue, -14578)]
    [InlineData(-100, -59)]
    [InlineData(0, -14)]
    [InlineData(100, 30)]
    [InlineData(short.MaxValue, 14549)]
    public void Test_short_extension_from_fahrenheit_to_réaumur_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromFahrenheit()
            .ToRéaumur();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -14578)]
    [InlineData(-100, -59)]
    [InlineData(0, -14)]
    [InlineData(100, 30)]
    [InlineData(short.MaxValue, 14549)]
    public void Test_short_extension_generic_from_fahrenheit_to_réaumur_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Fahrenheit>()
            .To<Réaumur>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
