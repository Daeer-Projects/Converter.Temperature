using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Gas;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToGasTests;

public class FromRankine
{
    [Theory]
    [InlineData(734, 1)]
    [InlineData(751, 1)]
    [InlineData(752, 2)]
    [InlineData(769, 2)]
    [InlineData(770, 3)]
    [InlineData(805, 3)]
    [InlineData(806, 4)]
    [InlineData(823, 4)]
    [InlineData(824, 5)]
    [InlineData(841, 5)]
    [InlineData(842, 6)]
    [InlineData(868, 6)]
    [InlineData(869, 7)]
    [InlineData(895, 7)]
    [InlineData(896, 8)]
    [InlineData(913, 8)]
    [InlineData(914, 9)]
    [InlineData(931, 9)]
    [InlineData(932, 10)]
    [InlineData(976, 10)]
    public void Test_short_extension_from_rankine_to_gas_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromRankine()
            .ToGas();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(734, 1)]
    [InlineData(751, 1)]
    [InlineData(752, 2)]
    [InlineData(769, 2)]
    [InlineData(770, 3)]
    [InlineData(805, 3)]
    [InlineData(806, 4)]
    [InlineData(823, 4)]
    [InlineData(824, 5)]
    [InlineData(841, 5)]
    [InlineData(842, 6)]
    [InlineData(868, 6)]
    [InlineData(869, 7)]
    [InlineData(895, 7)]
    [InlineData(896, 8)]
    [InlineData(913, 8)]
    [InlineData(914, 9)]
    [InlineData(931, 9)]
    [InlineData(932, 10)]
    [InlineData(976, 10)]
    public void Test_short_extension_generic_from_rankine_to_gas_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Rankine>()
            .To<Gas>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low for gas mark!")]
    [InlineData(733, "Temp too low for gas mark!")]
    [InlineData(977, "Temp too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too high for gas mark!")]
    public void Test_short_extension_from_rankine_to_gas_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromRankine()
            .ToGas());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low for gas mark!")]
    [InlineData(733, "Temp too low for gas mark!")]
    [InlineData(977, "Temp too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too high for gas mark!")]
    public void Test_short_extension_generic_from_rankine_to_gas_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Rankine>()
            .To<Gas>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
