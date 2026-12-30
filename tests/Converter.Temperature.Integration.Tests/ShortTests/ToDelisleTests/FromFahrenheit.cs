using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Delisle;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToDelisleTests;

public class FromFahrenheit
{
    [Theory]
    [InlineData(short.MinValue, 27483)]
    [InlineData(-100, 260)]
    [InlineData(-1, 178)]
    [InlineData(0, 177)]
    [InlineData(5, 173)]
    [InlineData(100, 93)]
    [InlineData(short.MaxValue, -27129)]
    public void Test_short_extension_from_fahrenheit_to_delisle_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromFahrenheit()
            .ToDelisle();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, 27483)]
    [InlineData(-100, 260)]
    [InlineData(-1, 178)]
    [InlineData(0, 177)]
    [InlineData(5, 173)]
    [InlineData(100, 93)]
    [InlineData(short.MaxValue, -27129)]
    public void Test_short_extension_generic_from_fahrenheit_to_delisle_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Fahrenheit>()
            .To<Delisle>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
