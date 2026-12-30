using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Delisle;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToDelisleTests;

public class FromGas
{
    [Theory]
    [InlineData(1, -75)]
    [InlineData(2, -98)]
    [InlineData(3, -120)]
    [InlineData(4, -135)]
    [InlineData(5, -153)]
    [InlineData(6, -176)]
    [InlineData(7, -195)]
    [InlineData(8, -210)]
    [InlineData(9, -225)]
    [InlineData(10, -248)]
    public void Test_short_extension_from_gas_to_delisle_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromGas()
            .ToDelisle();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(1, -75)]
    [InlineData(2, -98)]
    [InlineData(3, -120)]
    [InlineData(4, -135)]
    [InlineData(5, -153)]
    [InlineData(6, -176)]
    [InlineData(7, -195)]
    [InlineData(8, -210)]
    [InlineData(9, -225)]
    [InlineData(10, -248)]
    public void Test_short_extension_generic_from_gas_to_delisle_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Gas>()
            .To<Delisle>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low or too high for gas mark!")]
    [InlineData(0, "Temp too low or too high for gas mark!")]
    [InlineData(11, "Temp too low or too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too low or too high for gas mark!")]
    public void Test_short_extension_from_gas_to_delisle_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromGas()
            .ToDelisle());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low or too high for gas mark!")]
    [InlineData(0, "Temp too low or too high for gas mark!")]
    [InlineData(11, "Temp too low or too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too low or too high for gas mark!")]
    public void Test_short_extension_generic_from_gas_to_delisle_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Gas>()
            .To<Delisle>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
