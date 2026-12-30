using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Newton;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToNewtonTests;

public class FromDelisle
{
    [Theory]
    [InlineData(short.MinValue, 7242)]
    [InlineData(-100, 55)]
    [InlineData(-25, 39)]
    [InlineData(0, 33)]
    [InlineData(25, 28)]
    [InlineData(100, 11)]
    [InlineData(short.MaxValue, -7176)]
    public void Test_short_extension_from_delisle_to_newton_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromDelisle()
            .ToNewton();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, 7242)]
    [InlineData(-100, 55)]
    [InlineData(-25, 39)]
    [InlineData(0, 33)]
    [InlineData(25, 28)]
    [InlineData(100, 11)]
    [InlineData(short.MaxValue, -7176)]
    public void Test_short_extension_generic_from_delisle_to_newton_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Delisle>()
            .To<Newton>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
