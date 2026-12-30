using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Rømer;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToRømerTests;

public class FromCelsius
{
    [Theory]
    [InlineData(short.MinValue, -17196)]
    [InlineData(-100, -45)]
    [InlineData(-40, -14)]
    [InlineData(0, 8)]
    [InlineData(40, 29)]
    [InlineData(100, 60)]
    [InlineData(short.MaxValue, 17210)]
    public void Test_short_extension_from_celsius_to_rømer_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromCelsius()
            .ToRømer();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -17196)]
    [InlineData(-100, -45)]
    [InlineData(-40, -14)]
    [InlineData(0, 8)]
    [InlineData(40, 29)]
    [InlineData(100, 60)]
    [InlineData(short.MaxValue, 17210)]
    public void Test_short_extension_generic_from_celsius_to_rømer_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Celsius>()
            .To<Rømer>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
