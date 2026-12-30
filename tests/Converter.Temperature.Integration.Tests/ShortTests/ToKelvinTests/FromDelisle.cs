using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Kelvin;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToKelvinTests;

public class FromDelisle
{
    [Theory]
    [InlineData(short.MinValue, 22218)]
    [InlineData(-100, 440)]
    [InlineData(0, 373)]
    [InlineData(100, 306)]
    [InlineData(short.MaxValue, -21472)]
    public void Test_short_extension_from_delisle_to_kelvin_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromDelisle()
            .ToKelvin();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, 22218)]
    [InlineData(-100, 440)]
    [InlineData(0, 373)]
    [InlineData(100, 306)]
    [InlineData(short.MaxValue, -21472)]
    public void Test_short_extension_generic_from_delisle_to_kelvin_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Delisle>()
            .To<Kelvin>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
