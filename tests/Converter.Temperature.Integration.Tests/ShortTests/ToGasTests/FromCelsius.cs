using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Gas;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToGasTests;

public class FromCelsius
{
    [Theory]
    [InlineData(135, 1)]
    [InlineData(144, 1)]
    [InlineData(145, 2)]
    [InlineData(154, 2)]
    [InlineData(155, 3)]
    [InlineData(174, 3)]
    [InlineData(175, 4)]
    [InlineData(184, 4)]
    [InlineData(185, 5)]
    [InlineData(194, 5)]
    [InlineData(195, 6)]
    [InlineData(209, 6)]
    [InlineData(210, 7)]
    [InlineData(224, 7)]
    [InlineData(225, 8)]
    [InlineData(234, 8)]
    [InlineData(235, 9)]
    [InlineData(244, 9)]
    [InlineData(245, 10)]
    [InlineData(269, 10)]
    public void Test_short_extension_from_celsius_to_gas_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromCelsius()
            .ToGas();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(135, 1)]
    [InlineData(144, 1)]
    [InlineData(145, 2)]
    [InlineData(154, 2)]
    [InlineData(155, 3)]
    [InlineData(174, 3)]
    [InlineData(175, 4)]
    [InlineData(184, 4)]
    [InlineData(185, 5)]
    [InlineData(194, 5)]
    [InlineData(195, 6)]
    [InlineData(209, 6)]
    [InlineData(210, 7)]
    [InlineData(224, 7)]
    [InlineData(225, 8)]
    [InlineData(234, 8)]
    [InlineData(235, 9)]
    [InlineData(244, 9)]
    [InlineData(245, 10)]
    [InlineData(269, 10)]
    public void Test_short_extension_generic_from_celsius_to_gas_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Celsius>()
            .To<Gas>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low for gas mark!")]
    [InlineData(134, "Temp too low for gas mark!")]
    [InlineData(270, "Temp too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too high for gas mark!")]
    public void Test_short_extension_from_celsius_to_gas_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromCelsius()
            .ToGas());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low for gas mark!")]
    [InlineData(134, "Temp too low for gas mark!")]
    [InlineData(270, "Temp too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too high for gas mark!")]
    public void Test_short_extension_generic_from_celsius_to_gas_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Celsius>()
            .To<Gas>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
