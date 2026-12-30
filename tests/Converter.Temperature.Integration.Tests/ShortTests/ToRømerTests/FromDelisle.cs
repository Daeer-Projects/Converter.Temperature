using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Rømer;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToRømerTests;

public class FromDelisle
{
    [Theory]
    [InlineData(short.MinValue, 11529)]
    [InlineData(-100, 95)]
    [InlineData(-10, 64)]
    [InlineData(0, 60)]
    [InlineData(10, 57)]
    [InlineData(100, 25)]
    [InlineData(short.MaxValue, -11408)]
    public void Test_short_extension_from_delisle_to_rømer_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromDelisle()
            .ToRømer();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, 11529)]
    [InlineData(-100, 95)]
    [InlineData(-10, 64)]
    [InlineData(0, 60)]
    [InlineData(10, 57)]
    [InlineData(100, 25)]
    [InlineData(short.MaxValue, -11408)]
    public void Test_short_extension_generic_from_delisle_to_rømer_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Delisle>()
            .To<Rømer>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
