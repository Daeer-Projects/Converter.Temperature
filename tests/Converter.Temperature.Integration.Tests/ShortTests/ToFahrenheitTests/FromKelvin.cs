using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Fahrenheit;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToFahrenheitTests;

public class FromKelvin
{
    [Theory]
    [InlineData(-17949, short.MinValue)]
    [InlineData(-100, -640)]
    [InlineData(0, -460)]
    [InlineData(100, -280)]
    [InlineData(18459, short.MaxValue)]
    public void Test_short_extension_from_kelvin_to_fahrenheit_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromKelvin()
            .ToFahrenheit();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(-17949, short.MinValue)]
    [InlineData(-100, -640)]
    [InlineData(0, -460)]
    [InlineData(100, -280)]
    [InlineData(18459, short.MaxValue)]
    public void Test_short_extension_generic_from_kelvin_to_fahrenheit_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Kelvin>()
            .To<Fahrenheit>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-17950, "Value out of range for type.")]
    [InlineData(18460, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_from_kelvin_to_fahrenheit_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromKelvin()
            .ToFahrenheit());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-17950, "Value out of range for type.")]
    [InlineData(18460, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_generic_from_kelvin_to_fahrenheit_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Kelvin>()
            .To<Fahrenheit>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
