using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Rømer;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToRømerTests;

public class FromGas
{
    [Theory]
    [InlineData(1, 86)]
    [InlineData(2, 94)]
    [InlineData(3, 102)]
    [InlineData(4, 107)]
    [InlineData(5, 114)]
    [InlineData(6, 121)]
    [InlineData(7, 128)]
    [InlineData(8, 134)]
    [InlineData(9, 139)]
    [InlineData(10, 147)]
    public void Test_short_extension_from_gas_to_rømer_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromGas()
            .ToRømer();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(1, 86)]
    [InlineData(2, 94)]
    [InlineData(3, 102)]
    [InlineData(4, 107)]
    [InlineData(5, 114)]
    [InlineData(6, 121)]
    [InlineData(7, 128)]
    [InlineData(8, 134)]
    [InlineData(9, 139)]
    [InlineData(10, 147)]
    public void Test_short_extension_generic_from_gas_to_rømer_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Gas>()
            .To<Rømer>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low or too high for gas mark!")]
    [InlineData(0, "Temp too low or too high for gas mark!")]
    [InlineData(11, "Temp too low or too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too low or too high for gas mark!")]
    public void Test_short_extension_from_gas_to_rømer_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromGas()
            .ToRømer());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low or too high for gas mark!")]
    [InlineData(0, "Temp too low or too high for gas mark!")]
    [InlineData(11, "Temp too low or too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too low or too high for gas mark!")]
    public void Test_short_extension_generic_from_gas_to_rømer_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Gas>()
            .To<Rømer>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
