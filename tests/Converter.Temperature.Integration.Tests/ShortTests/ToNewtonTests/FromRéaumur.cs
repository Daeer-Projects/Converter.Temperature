using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Newton;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToNewtonTests;

public class FromRéaumur
{
    [Theory]
    [InlineData(short.MinValue, -13517)]
    [InlineData(-100, -41)]
    [InlineData(-40, -17)]
    [InlineData(0, 0)]
    [InlineData(40, 17)]
    [InlineData(100, 41)]
    [InlineData(short.MaxValue, 13516)]
    public void Test_short_extension_from_réaumur_to_newton_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromRéaumur()
            .ToNewton();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -13517)]
    [InlineData(-100, -41)]
    [InlineData(-40, -17)]
    [InlineData(0, 0)]
    [InlineData(40, 17)]
    [InlineData(100, 41)]
    [InlineData(short.MaxValue, 13516)]
    public void Test_short_extension_generic_from_réaumur_to_newton_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Réaumur>()
            .To<Newton>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
