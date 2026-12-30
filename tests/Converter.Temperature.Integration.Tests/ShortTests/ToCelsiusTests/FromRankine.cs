using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Celsius;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToCelsiusTests;

public class FromRankine
{
    [Theory]
    [InlineData(short.MinValue, -18478)]
    [InlineData(-100, -329)]
    [InlineData(0, -273)]
    [InlineData(100, -218)]
    [InlineData(short.MaxValue, 17931)]
    public void Test_short_extension_from_rankine_to_celsius_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromRankine()
            .ToCelsius();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -18478)]
    [InlineData(-100, -329)]
    [InlineData(0, -273)]
    [InlineData(100, -218)]
    [InlineData(short.MaxValue, 17931)]
    public void Test_short_extension_generic_from_rankine_to_celsius_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Rankine>()
            .To<Celsius>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
