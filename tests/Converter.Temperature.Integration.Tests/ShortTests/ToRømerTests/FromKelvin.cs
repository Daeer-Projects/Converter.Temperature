using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Rømer;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToRømerTests;

public class FromKelvin
{
    [Theory]
    [InlineData(short.MinValue, -17339)]
    [InlineData(-100, -188)]
    [InlineData(0, -136)]
    [InlineData(100, -83)]
    [InlineData(short.MaxValue, 17067)]
    public void Test_short_extension_from_kelvin_to_rømer_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromKelvin()
            .ToRømer();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -17339)]
    [InlineData(-100, -188)]
    [InlineData(0, -136)]
    [InlineData(100, -83)]
    [InlineData(short.MaxValue, 17067)]
    public void Test_short_extension_generic_from_kelvin_to_rømer_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Kelvin>()
            .To<Rømer>();

        // Assert.
        result.Should()
            .Be(expected);
    }
}
