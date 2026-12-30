using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Newton;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToNewtonTests;

public class FromRankine
{
    [Theory]
    [InlineData(short.MinValue, -6098)]
    [InlineData(-100, -108)]
    [InlineData(0, -90)]
    [InlineData(100, -72)]
    [InlineData(short.MaxValue, 5917)]
    public void Test_short_extension_from_rankine_to_newton_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromRankine()
            .ToNewton();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -6098)]
    [InlineData(-100, -108)]
    [InlineData(0, -90)]
    [InlineData(100, -72)]
    [InlineData(short.MaxValue, 5917)]
    public void Test_short_extension_generic_from_rankine_to_newton_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Rankine>()
            .To<Newton>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
