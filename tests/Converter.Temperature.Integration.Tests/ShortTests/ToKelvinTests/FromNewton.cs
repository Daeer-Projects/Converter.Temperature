using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Kelvin;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToKelvinTests;

public class FromNewton
{
    [Theory]
    [InlineData(-10903, -32766)]
    [InlineData(-100, -30)]
    [InlineData(0, 273)]
    [InlineData(100, 576)]
    [InlineData(10723, short.MaxValue)]
    public void Test_short_extension_from_newton_to_kelvin_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromNewton()
            .ToKelvin();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(-10903, -32766)]
    [InlineData(-100, -30)]
    [InlineData(0, 273)]
    [InlineData(100, 576)]
    [InlineData(10723, short.MaxValue)]
    public void Test_short_extension_generic_from_newton_to_kelvin_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Newton>()
            .To<Kelvin>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-10904, "Value out of range for type.")]
    [InlineData(10724, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_from_newton_to_kelvin_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromNewton()
            .ToKelvin());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-10904, "Value out of range for type.")]
    [InlineData(10724, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_generic_from_newton_to_kelvin_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Newton>()
            .To<Kelvin>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
