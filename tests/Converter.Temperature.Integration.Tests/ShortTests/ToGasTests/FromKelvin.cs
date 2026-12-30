using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Gas;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToGasTests;

public class FromKelvin
{
    [Theory]
    [InlineData(408, 1)]
    [InlineData(417, 1)]
    [InlineData(418, 2)]
    [InlineData(427, 2)]
    [InlineData(428, 3)]
    [InlineData(447, 3)]
    [InlineData(448, 4)]
    [InlineData(457, 4)]
    [InlineData(458, 5)]
    [InlineData(467, 5)]
    [InlineData(468, 6)]
    [InlineData(482, 6)]
    [InlineData(483, 7)]
    [InlineData(497, 7)]
    [InlineData(498, 8)]
    [InlineData(507, 8)]
    [InlineData(508, 9)]
    [InlineData(517, 9)]
    [InlineData(518, 10)]
    [InlineData(542, 10)]
    public void Test_short_extension_from_kelvin_to_gas_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromKelvin()
            .ToGas();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(408, 1)]
    [InlineData(417, 1)]
    [InlineData(418, 2)]
    [InlineData(427, 2)]
    [InlineData(428, 3)]
    [InlineData(447, 3)]
    [InlineData(448, 4)]
    [InlineData(457, 4)]
    [InlineData(458, 5)]
    [InlineData(467, 5)]
    [InlineData(468, 6)]
    [InlineData(482, 6)]
    [InlineData(483, 7)]
    [InlineData(497, 7)]
    [InlineData(498, 8)]
    [InlineData(507, 8)]
    [InlineData(508, 9)]
    [InlineData(517, 9)]
    [InlineData(518, 10)]
    [InlineData(542, 10)]
    public void Test_short_extension_generic_from_kelvin_to_gas_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Kelvin>()
            .To<Gas>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low for gas mark!")]
    [InlineData(407, "Temp too low for gas mark!")]
    [InlineData(543, "Temp too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too high for gas mark!")]
    public void Test_short_extension_from_kelvin_to_gas_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromKelvin()
            .ToGas());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low for gas mark!")]
    [InlineData(407, "Temp too low for gas mark!")]
    [InlineData(543, "Temp too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too high for gas mark!")]
    public void Test_short_extension_generic_from_kelvin_to_gas_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Kelvin>()
            .To<Gas>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
