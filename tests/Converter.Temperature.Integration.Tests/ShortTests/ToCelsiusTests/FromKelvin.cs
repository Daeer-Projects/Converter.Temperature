using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Celsius;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToCelsiusTests;

public class FromKelvin
{
    [Theory]
    [InlineData(-32495, short.MinValue)]
    [InlineData(-100, -373)]
    [InlineData(0, -273)]
    [InlineData(100, -173)]
    [InlineData(short.MaxValue, 32494)]
    public void Test_short_extension_from_kelvin_to_celsius_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromKelvin()
            .ToCelsius();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(-32495, short.MinValue)]
    [InlineData(-100, -373)]
    [InlineData(0, -273)]
    [InlineData(100, -173)]
    [InlineData(short.MaxValue, 32494)]
    public void Test_short_extension_generic_from_kelvin_to_celsius_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Kelvin>()
            .To<Celsius>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-32496, "Value out of range for type.")]
    public void Test_short_extension_from_kelvin_to_celsius_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromKelvin()
            .ToCelsius());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-32496, "Value out of range for type.")]
    public void Test_short_extension_generic_from_kelvin_to_celsius_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Kelvin>()
            .To<Celsius>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
