using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Fahrenheit;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToFahrenheitTests;

public class FromGas
{
    [Theory]
    [InlineData(1, 302)]
    [InlineData(2, 329)]
    [InlineData(3, 356)]
    [InlineData(4, 374)]
    [InlineData(5, 396)]
    [InlineData(6, 423)]
    [InlineData(7, 446)]
    [InlineData(8, 464)]
    [InlineData(9, 482)]
    [InlineData(10, 509)]
    public void Test_short_extension_from_gas_to_fahrenheit_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromGas()
            .ToFahrenheit();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(1, 302)]
    [InlineData(2, 329)]
    [InlineData(3, 356)]
    [InlineData(4, 374)]
    [InlineData(5, 396)]
    [InlineData(6, 423)]
    [InlineData(7, 446)]
    [InlineData(8, 464)]
    [InlineData(9, 482)]
    [InlineData(10, 509)]
    public void Test_short_extension_generic_from_gas_to_fahrenheit_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Gas>()
            .To<Fahrenheit>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low or too high for gas mark!")]
    [InlineData(0, "Temp too low or too high for gas mark!")]
    [InlineData(11, "Temp too low or too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too low or too high for gas mark!")]
    public void Test_short_extension_from_gas_to_fahrenheit_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromGas()
            .ToFahrenheit());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low or too high for gas mark!")]
    [InlineData(0, "Temp too low or too high for gas mark!")]
    [InlineData(11, "Temp too low or too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too low or too high for gas mark!")]
    public void Test_short_extension_generic_from_gas_to_fahrenheit_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Gas>()
            .To<Fahrenheit>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
