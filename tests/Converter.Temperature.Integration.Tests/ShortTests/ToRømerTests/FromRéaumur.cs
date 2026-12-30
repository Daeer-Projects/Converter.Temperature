using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Rømer;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToRømerTests;

public class FromRéaumur
{
    [Theory]
    [InlineData(short.MinValue, -21497)]
    [InlineData(-100, -58)]
    [InlineData(-32, -14)]
    [InlineData(0, 8)]
    [InlineData(32, 29)]
    [InlineData(100, 73)]
    [InlineData(short.MaxValue, 21511)]
    public void Test_short_extension_from_réaumur_to_rømer_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromRéaumur()
            .ToRømer();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -21497)]
    [InlineData(-100, -58)]
    [InlineData(-32, -14)]
    [InlineData(0, 8)]
    [InlineData(32, 29)]
    [InlineData(100, 73)]
    [InlineData(short.MaxValue, 21511)]
    public void Test_short_extension_generic_from_réaumur_to_rømer_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Réaumur>()
            .To<Rømer>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
