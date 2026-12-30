using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Réaumur;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToRéaumurTests;

public class FromRankine
{
    [Theory]
    [InlineData(short.MinValue, -14782)]
    [InlineData(-100, -263)]
    [InlineData(0, -219)]
    [InlineData(100, -174)]
    [InlineData(short.MaxValue, 14345)]
    public void Test_short_extension_from_rankine_to_réaumur_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromRankine()
            .ToRéaumur();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -14782)]
    [InlineData(-100, -263)]
    [InlineData(0, -219)]
    [InlineData(100, -174)]
    [InlineData(short.MaxValue, 14345)]
    public void Test_short_extension_generic_from_rankine_to_réaumur_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Rankine>()
            .To<Réaumur>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
