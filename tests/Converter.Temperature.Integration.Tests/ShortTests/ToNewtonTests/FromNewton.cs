using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Newton;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToNewtonTests;

public class FromNewton
{
    [Theory]
    [InlineData(short.MinValue, short.MinValue)]
    [InlineData(-100, -100)]
    [InlineData(0, 0)]
    [InlineData(100, 100)]
    [InlineData(short.MaxValue, short.MaxValue)]
    public void Test_short_extension_from_newton_to_newton_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromNewton()
            .ToNewton();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, short.MinValue)]
    [InlineData(-100, -100)]
    [InlineData(0, 0)]
    [InlineData(100, 100)]
    [InlineData(short.MaxValue, short.MaxValue)]
    public void Test_short_extension_generic_from_newton_to_newton_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Newton>()
            .To<Newton>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
