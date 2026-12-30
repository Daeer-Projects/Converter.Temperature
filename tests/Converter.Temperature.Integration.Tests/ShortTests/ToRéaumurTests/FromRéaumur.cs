using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Réaumur;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToRéaumurTests;

public class FromRéaumur
{
    [Theory]
    [InlineData(short.MinValue, short.MinValue)]
    [InlineData(-100, -100)]
    [InlineData(0, 0)]
    [InlineData(100, 100)]
    [InlineData(short.MaxValue, short.MaxValue)]
    public void Test_short_extension_from_réaumur_to_réaumur_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromRéaumur()
            .ToRéaumur();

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
    public void Test_short_extension_generic_from_réaumur_to_réaumur_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Réaumur>()
            .To<Réaumur>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
