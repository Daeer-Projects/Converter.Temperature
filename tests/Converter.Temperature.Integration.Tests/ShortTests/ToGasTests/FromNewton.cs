using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Gas;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToGasTests;

public class FromNewton
{
    [Theory]
    [InlineData(45, 1)]
    [InlineData(47, 1)]
    [InlineData(48, 2)]
    [InlineData(50, 2)]
    [InlineData(51, 3)]
    [InlineData(57, 3)]
    [InlineData(58, 4)]
    [InlineData(60, 4)]
    [InlineData(61, 5)]
    [InlineData(64, 5)]
    [InlineData(65, 6)]
    [InlineData(69, 6)]
    [InlineData(70, 7)]
    [InlineData(74, 7)]
    [InlineData(75, 8)]
    [InlineData(77, 8)]
    [InlineData(78, 9)]
    [InlineData(80, 9)]
    [InlineData(81, 10)]
    [InlineData(88, 10)]
    public void Test_short_extension_from_newton_to_gas_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromNewton()
            .ToGas();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(45, 1)]
    [InlineData(47, 1)]
    [InlineData(48, 2)]
    [InlineData(50, 2)]
    [InlineData(51, 3)]
    [InlineData(57, 3)]
    [InlineData(58, 4)]
    [InlineData(60, 4)]
    [InlineData(61, 5)]
    [InlineData(64, 5)]
    [InlineData(65, 6)]
    [InlineData(69, 6)]
    [InlineData(70, 7)]
    [InlineData(74, 7)]
    [InlineData(75, 8)]
    [InlineData(77, 8)]
    [InlineData(78, 9)]
    [InlineData(80, 9)]
    [InlineData(81, 10)]
    [InlineData(88, 10)]
    public void Test_short_extension_generic_from_newton_to_gas_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Newton>()
            .To<Gas>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low for gas mark!")]
    [InlineData(44, "Temp too low for gas mark!")]
    [InlineData(89, "Temp too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too high for gas mark!")]
    public void Test_short_extension_from_newton_to_gas_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromNewton()
            .ToGas());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low for gas mark!")]
    [InlineData(44, "Temp too low for gas mark!")]
    [InlineData(89, "Temp too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too high for gas mark!")]
    public void Test_short_extension_generic_from_newton_to_gas_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Newton>()
            .To<Gas>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
