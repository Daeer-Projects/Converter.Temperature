using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Kelvin;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToKelvinTests;

public class FromCelsius
{
    [Theory]
    [InlineData(short.MinValue, -32495)]
    [InlineData(-100, 173)]
    [InlineData(0, 273)]
    [InlineData(100, 373)]
    [InlineData(32494, short.MaxValue)]
    public void Test_short_extension_from_celsius_to_kelvin_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromCelsius()
            .ToKelvin();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -32495)]
    [InlineData(-100, 173)]
    [InlineData(0, 273)]
    [InlineData(100, 373)]
    [InlineData(32494, short.MaxValue)]
    public void Test_short_extension_generic_from_celsius_to_kelvin_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Celsius>()
            .To<Kelvin>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(32495, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_from_celsius_to_kelvin_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromCelsius()
            .ToKelvin());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(32495, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_generic_from_celsius_to_kelvin_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Celsius>()
            .To<Kelvin>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
