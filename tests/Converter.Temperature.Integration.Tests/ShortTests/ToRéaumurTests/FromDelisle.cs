using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Réaumur;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToRéaumurTests;

public class FromDelisle
{
    [Theory]
    [InlineData(short.MinValue, 17556)]
    [InlineData(-100, 133)]
    [InlineData(0, 80)]
    [InlineData(100, 27)]
    [InlineData(short.MaxValue, -17396)]
    public void Test_short_extension_from_delisle_to_réaumur_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromDelisle()
            .ToRéaumur();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, 17556)]
    [InlineData(-100, 133)]
    [InlineData(0, 80)]
    [InlineData(100, 27)]
    [InlineData(short.MaxValue, -17396)]
    public void Test_short_extension_generic_from_delisle_to_réaumur_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Delisle>()
            .To<Réaumur>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
