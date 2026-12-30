using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Rømer;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToRømerTests;

public class FromFahrenheit
{
    [Theory]
    [InlineData(short.MinValue, -9559)]
    [InlineData(-100, -31)]
    [InlineData(-16, -7)]
    [InlineData(0, -2)]
    [InlineData(8, 1)]
    [InlineData(100, 27)]
    [InlineData(short.MaxValue, 9555)]
    public void Test_short_extension_from_fahrenheit_to_rømer_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromFahrenheit()
            .ToRømer();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -9559)]
    [InlineData(-100, -31)]
    [InlineData(-16, -7)]
    [InlineData(0, -2)]
    [InlineData(8, 1)]
    [InlineData(100, 27)]
    [InlineData(short.MaxValue, 9555)]
    public void Test_short_extension_generic_from_fahrenheit_to_rømer_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Fahrenheit>()
            .To<Rømer>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
