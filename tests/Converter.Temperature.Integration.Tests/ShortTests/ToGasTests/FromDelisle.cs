using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Gas;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToGasTests;

public class FromDelisle
{
    [Theory]
    [InlineData(-254, 10)]
    [InlineData(-217, 10)]
    [InlineData(-216, 9)]
    [InlineData(-202, 9)]
    [InlineData(-201, 8)]
    [InlineData(-187, 8)]
    [InlineData(-186, 7)]
    [InlineData(-165, 7)]
    [InlineData(-164, 6)]
    [InlineData(-142, 6)]
    [InlineData(-141, 5)]
    [InlineData(-127, 5)]
    [InlineData(-126, 4)]
    [InlineData(-112, 4)]
    [InlineData(-111, 3)]
    [InlineData(-82, 3)]
    [InlineData(-81, 2)]
    [InlineData(-67, 2)]
    [InlineData(-66, 1)]
    [InlineData(-52, 1)]
    public void Test_short_extension_from_delisle_to_gas_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromDelisle()
            .ToGas();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(-254, 10)]
    [InlineData(-217, 10)]
    [InlineData(-216, 9)]
    [InlineData(-202, 9)]
    [InlineData(-201, 8)]
    [InlineData(-187, 8)]
    [InlineData(-186, 7)]
    [InlineData(-165, 7)]
    [InlineData(-164, 6)]
    [InlineData(-142, 6)]
    [InlineData(-141, 5)]
    [InlineData(-127, 5)]
    [InlineData(-126, 4)]
    [InlineData(-112, 4)]
    [InlineData(-111, 3)]
    [InlineData(-82, 3)]
    [InlineData(-81, 2)]
    [InlineData(-67, 2)]
    [InlineData(-66, 1)]
    [InlineData(-52, 1)]
    public void Test_short_extension_generic_from_delisle_to_gas_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Delisle>()
            .To<Gas>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too high for gas mark!")]
    [InlineData(-255, "Temp too high for gas mark!")]
    [InlineData(-51, "Temp too low for gas mark!")]
    [InlineData(short.MaxValue, "Temp too low for gas mark!")]
    public void Test_short_extension_from_delisle_to_gas_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromDelisle()
            .ToGas());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too high for gas mark!")]
    [InlineData(-255, "Temp too high for gas mark!")]
    [InlineData(-51, "Temp too low for gas mark!")]
    [InlineData(short.MaxValue, "Temp too low for gas mark!")]
    public void Test_short_extension_generic_from_delisle_to_gas_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Delisle>()
            .To<Gas>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
