using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Fahrenheit;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToFahrenheitTests;

public class FromRankine
{
    [Theory]
    [InlineData(-32308, short.MinValue)]
    [InlineData(-100, -560)]
    [InlineData(0, -460)]
    [InlineData(100, -360)]
    [InlineData(short.MaxValue, 32307)]
    public void Test_short_extension_from_rankine_to_fahrenheit_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromRankine()
            .ToFahrenheit();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(-32308, short.MinValue)]
    [InlineData(-100, -560)]
    [InlineData(0, -460)]
    [InlineData(100, -360)]
    [InlineData(short.MaxValue, 32307)]
    public void Test_short_extension_generic_from_rankine_to_fahrenheit_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Rankine>()
            .To<Fahrenheit>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-32309, "Value out of range for type.")]
    public void Test_short_extension_from_rankine_to_fahrenheit_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromRankine()
            .ToFahrenheit());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-32309, "Value out of range for type.")]
    public void Test_short_extension_generic_from_rankine_to_fahrenheit_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Rankine>()
            .To<Fahrenheit>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
