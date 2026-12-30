using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Rømer;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToRømerTests;

public class FromRankine
{
    [Theory]
    [InlineData(short.MinValue, -9693)]
    [InlineData(-100, -165)]
    [InlineData(0, -136)]
    [InlineData(100, -107)]
    [InlineData(short.MaxValue, 9421)]
    public void Test_short_extension_from_rankine_to_rømer_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromRankine()
            .ToRømer();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -9693)]
    [InlineData(-100, -165)]
    [InlineData(0, -136)]
    [InlineData(100, -107)]
    [InlineData(short.MaxValue, 9421)]
    public void Test_short_extension_generic_from_rankine_to_rømer_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Rankine>()
            .To<Rømer>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
