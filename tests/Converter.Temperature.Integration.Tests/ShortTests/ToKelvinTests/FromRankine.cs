using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Kelvin;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToKelvinTests;

public class FromRankine
{
    [Theory]
    [InlineData(short.MinValue, -18204)]
    [InlineData(-100, -56)]
    [InlineData(0, 0)]
    [InlineData(100, 56)]
    [InlineData(short.MaxValue, 18204)]
    public void Test_short_extension_from_rankine_to_kelvin_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromRankine()
            .ToKelvin();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -18204)]
    [InlineData(-100, -56)]
    [InlineData(0, 0)]
    [InlineData(100, 56)]
    [InlineData(short.MaxValue, 18204)]
    public void Test_short_extension_generic_from_rankine_to_kelvin_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Rankine>()
            .To<Kelvin>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
