using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Delisle;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToDelisleTests;

public class FromRankine
{
    [Theory]
    [InlineData(short.MinValue, 27866)]
    [InlineData(-100, 643)]
    [InlineData(0, 560)]
    [InlineData(100, 476)]
    [InlineData(short.MaxValue, -26746)]
    public void Test_short_extension_from_rankine_to_delisle_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromRankine()
            .ToDelisle();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, 27866)]
    [InlineData(-100, 643)]
    [InlineData(0, 560)]
    [InlineData(100, 476)]
    [InlineData(short.MaxValue, -26746)]
    public void Test_short_extension_generic_from_rankine_to_delisle_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Rankine>()
            .To<Delisle>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
