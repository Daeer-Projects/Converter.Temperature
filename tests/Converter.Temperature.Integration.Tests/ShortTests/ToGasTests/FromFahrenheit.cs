using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Gas;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToGasTests;

public class FromFahrenheit
{
    [Theory]
    [InlineData(275, 1)]
    [InlineData(292, 1)]
    [InlineData(293, 2)]
    [InlineData(310, 2)]
    [InlineData(311, 3)]
    [InlineData(346, 3)]
    [InlineData(347, 4)]
    [InlineData(364, 4)]
    [InlineData(365, 5)]
    [InlineData(382, 5)]
    [InlineData(383, 6)]
    [InlineData(409, 6)]
    [InlineData(410, 7)]
    [InlineData(436, 7)]
    [InlineData(437, 8)]
    [InlineData(454, 8)]
    [InlineData(455, 9)]
    [InlineData(472, 9)]
    [InlineData(473, 10)]
    [InlineData(517, 10)]
    public void Test_short_extension_from_fahrenheit_to_gas_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromFahrenheit()
            .ToGas();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(275, 1)]
    [InlineData(292, 1)]
    [InlineData(293, 2)]
    [InlineData(310, 2)]
    [InlineData(311, 3)]
    [InlineData(346, 3)]
    [InlineData(347, 4)]
    [InlineData(364, 4)]
    [InlineData(365, 5)]
    [InlineData(382, 5)]
    [InlineData(383, 6)]
    [InlineData(409, 6)]
    [InlineData(410, 7)]
    [InlineData(436, 7)]
    [InlineData(437, 8)]
    [InlineData(454, 8)]
    [InlineData(455, 9)]
    [InlineData(472, 9)]
    [InlineData(473, 10)]
    [InlineData(517, 10)]
    public void Test_short_extension_generic_from_fahrenheit_to_gas_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Fahrenheit>()
            .To<Gas>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low for gas mark!")]
    [InlineData(274, "Temp too low for gas mark!")]
    [InlineData(518, "Temp too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too high for gas mark!")]
    public void Test_short_extension_from_fahrenheit_to_gas_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromFahrenheit()
            .ToGas());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low for gas mark!")]
    [InlineData(274, "Temp too low for gas mark!")]
    [InlineData(518, "Temp too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too high for gas mark!")]
    public void Test_short_extension_generic_from_fahrenheit_to_gas_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Fahrenheit>()
            .To<Gas>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
