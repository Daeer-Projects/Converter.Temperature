using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Fahrenheit;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToFahrenheitTests;

public class FromCelsius
{
    [Theory]
    [InlineData(-18222, short.MinValue)]
    [InlineData(-100, -148)]
    [InlineData(0, 32)]
    [InlineData(100, 212)]
    [InlineData(18186, short.MaxValue)]
    public void Test_short_extension_from_celsius_to_fahrenheit_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromCelsius()
            .ToFahrenheit();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(-18222, short.MinValue)]
    [InlineData(-100, -148)]
    [InlineData(0, 32)]
    [InlineData(100, 212)]
    [InlineData(18186, short.MaxValue)]
    public void Test_short_extension_generic_from_celsius_to_fahrenheit_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Celsius>()
            .To<Fahrenheit>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-18223, "Value out of range for type.")]
    [InlineData(18187, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_from_celsius_to_fahrenheit_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromCelsius()
            .ToFahrenheit());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-18223, "Value out of range for type.")]
    [InlineData(18187, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_generic_from_celsius_to_fahrenheit_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Celsius>()
            .To<Fahrenheit>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
