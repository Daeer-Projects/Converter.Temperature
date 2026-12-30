using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Rankine;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToRankineTests;

public class FromGas
{
    [Theory]
    [InlineData(1, 762)]
    [InlineData(2, 789)]
    [InlineData(3, 816)]
    [InlineData(4, 834)]
    [InlineData(5, 855)]
    [InlineData(6, 882)]
    [InlineData(7, 906)]
    [InlineData(8, 924)]
    [InlineData(9, 942)]
    [InlineData(10, 969)]
    public void Test_short_extension_from_gas_to_rankine_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromGas()
            .ToRankine();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(1, 762)]
    [InlineData(2, 789)]
    [InlineData(3, 816)]
    [InlineData(4, 834)]
    [InlineData(5, 855)]
    [InlineData(6, 882)]
    [InlineData(7, 906)]
    [InlineData(8, 924)]
    [InlineData(9, 942)]
    [InlineData(10, 969)]
    public void Test_short_extension_generic_from_gas_to_rankine_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Gas>()
            .To<Rankine>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low or too high for gas mark!")]
    [InlineData(0, "Temp too low or too high for gas mark!")]
    [InlineData(11, "Temp too low or too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too low or too high for gas mark!")]
    public void Test_short_extension_from_gas_to_rankine_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromGas()
            .ToRankine());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low or too high for gas mark!")]
    [InlineData(0, "Temp too low or too high for gas mark!")]
    [InlineData(11, "Temp too low or too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too low or too high for gas mark!")]
    public void Test_short_extension_generic_from_gas_to_rankine_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Gas>()
            .To<Rankine>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
