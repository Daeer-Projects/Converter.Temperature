using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Celsius;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToCelsiusTests;

public class FromRéaumur
{
    [Theory]
    [InlineData(-26214, short.MinValue)]
    [InlineData(-100, -125)]
    [InlineData(-2, -3)]
    [InlineData(0, 0)]
    [InlineData(2, 3)]
    [InlineData(100, 125)]
    [InlineData(26213, 32766)]
    public void Test_short_extension_from_réaumur_to_celsius_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromRéaumur()
            .ToCelsius();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(-26214, short.MinValue)]
    [InlineData(-100, -125)]
    [InlineData(-2, -3)]
    [InlineData(0, 0)]
    [InlineData(2, 3)]
    [InlineData(100, 125)]
    [InlineData(26213, 32766)]
    public void Test_short_extension_generic_from_réaumur_to_celsius_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Réaumur>()
            .To<Celsius>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-26215, "Value out of range for type.")]
    [InlineData(26214, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_from_réaumur_to_celsius_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromRéaumur()
            .ToCelsius());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-26215, "Value out of range for type.")]
    [InlineData(26214, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_generic_from_réaumur_to_celsius_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Réaumur>()
            .To<Celsius>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
