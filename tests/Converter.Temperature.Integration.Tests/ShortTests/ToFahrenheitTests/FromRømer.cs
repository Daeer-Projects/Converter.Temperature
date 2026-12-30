using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Fahrenheit;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToFahrenheitTests;

public class FromRømer
{
    [Theory]
    [InlineData(-9559, -32767)]
    [InlineData(-100, -337)]
    [InlineData(0, 6)]
    [InlineData(100, 349)]
    [InlineData(9555, 32766)]
    public void Test_short_extension_from_rømer_to_fahrenheit_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromRømer()
            .ToFahrenheit();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(-9559, -32767)]
    [InlineData(-100, -337)]
    [InlineData(0, 6)]
    [InlineData(100, 349)]
    [InlineData(9555, 32766)]
    public void Test_short_extension_generic_from_rømer_to_fahrenheit_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Rømer>()
            .To<Fahrenheit>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-9560, "Value out of range for type.")]
    [InlineData(9556, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_from_rømer_to_fahrenheit_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromRømer()
            .ToFahrenheit());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-9560, "Value out of range for type.")]
    [InlineData(9556, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_generic_from_rømer_to_fahrenheit_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Rømer>()
            .To<Fahrenheit>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
