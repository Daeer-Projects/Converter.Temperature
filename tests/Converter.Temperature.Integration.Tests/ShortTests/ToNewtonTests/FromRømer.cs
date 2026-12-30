using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Newton;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToNewtonTests;

public class FromRømer
{
    [Theory]
    [InlineData(short.MinValue, -20602)]
    [InlineData(-100, -68)]
    [InlineData(0, -5)]
    [InlineData(100, 58)]
    [InlineData(short.MaxValue, 20592)]
    public void Test_short_extension_from_rømer_to_newton_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromRømer()
            .ToNewton();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -20602)]
    [InlineData(-100, -68)]
    [InlineData(0, -5)]
    [InlineData(100, 58)]
    [InlineData(short.MaxValue, 20592)]
    public void Test_short_extension_generic_from_rømer_to_newton_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Rømer>()
            .To<Newton>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
