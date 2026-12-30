using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Kelvin;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToKelvinTests;

public class FromRéaumur
{
    [Theory]
    [InlineData(-26433, short.MinValue)]
    [InlineData(-100, 148)]
    [InlineData(0, 273)]
    [InlineData(100, 398)]
    [InlineData(25995, short.MaxValue)]
    public void Test_short_extension_from_réaumur_to_kelvin_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromRéaumur()
            .ToKelvin();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(-26433, short.MinValue)]
    [InlineData(-100, 148)]
    [InlineData(0, 273)]
    [InlineData(100, 398)]
    [InlineData(25995, short.MaxValue)]
    public void Test_short_extension_generic_from_réaumur_to_kelvin_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Réaumur>()
            .To<Kelvin>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-26434, "Value out of range for type.")]
    [InlineData(25996, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_from_réaumur_to_kelvin_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromRéaumur()
            .ToKelvin());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-26434, "Value out of range for type.")]
    [InlineData(25996, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_generic_from_réaumur_to_kelvin_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Réaumur>()
            .To<Kelvin>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
