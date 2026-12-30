using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Kelvin;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToKelvinTests;

public class FromGas
{
    [Theory]
    [InlineData(1, 423)]
    [InlineData(2, 438)]
    [InlineData(3, 453)]
    [InlineData(4, 463)]
    [InlineData(5, 475)]
    [InlineData(6, 490)]
    [InlineData(7, 503)]
    [InlineData(8, 513)]
    [InlineData(9, 523)]
    [InlineData(10, 538)]
    public void Test_short_extension_from_gas_to_kelvin_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromGas()
            .ToKelvin();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(1, 423)]
    [InlineData(2, 438)]
    [InlineData(3, 453)]
    [InlineData(4, 463)]
    [InlineData(5, 475)]
    [InlineData(6, 490)]
    [InlineData(7, 503)]
    [InlineData(8, 513)]
    [InlineData(9, 523)]
    [InlineData(10, 538)]
    public void Test_short_extension_generic_from_gas_to_kelvin_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Gas>()
            .To<Kelvin>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low or too high for gas mark!")]
    [InlineData(0, "Temp too low or too high for gas mark!")]
    [InlineData(11, "Temp too low or too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too low or too high for gas mark!")]
    public void Test_short_extension_from_gas_to_kelvin_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromGas()
            .ToKelvin());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low or too high for gas mark!")]
    [InlineData(0, "Temp too low or too high for gas mark!")]
    [InlineData(11, "Temp too low or too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too low or too high for gas mark!")]
    public void Test_short_extension_generic_from_gas_to_kelvin_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Gas>()
            .To<Kelvin>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
