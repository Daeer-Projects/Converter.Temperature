using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Gas;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToGasTests;

public class FromRømer
{
    [Theory]
    [InlineData(79, 1)]
    [InlineData(83, 1)]
    [InlineData(84, 2)]
    [InlineData(88, 2)]
    [InlineData(89, 3)]
    [InlineData(99, 3)]
    [InlineData(100, 4)]
    [InlineData(104, 4)]
    [InlineData(105, 5)]
    [InlineData(109, 5)]
    [InlineData(110, 6)]
    [InlineData(117, 6)]
    [InlineData(118, 7)]
    [InlineData(125, 7)]
    [InlineData(126, 8)]
    [InlineData(130, 8)]
    [InlineData(131, 9)]
    [InlineData(135, 9)]
    [InlineData(136, 10)]
    [InlineData(148, 10)]
    public void Test_short_extension_from_rømer_to_gas_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromRømer()
            .ToGas();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(79, 1)]
    [InlineData(83, 1)]
    [InlineData(84, 2)]
    [InlineData(88, 2)]
    [InlineData(89, 3)]
    [InlineData(99, 3)]
    [InlineData(100, 4)]
    [InlineData(104, 4)]
    [InlineData(105, 5)]
    [InlineData(109, 5)]
    [InlineData(110, 6)]
    [InlineData(117, 6)]
    [InlineData(118, 7)]
    [InlineData(125, 7)]
    [InlineData(126, 8)]
    [InlineData(130, 8)]
    [InlineData(131, 9)]
    [InlineData(135, 9)]
    [InlineData(136, 10)]
    [InlineData(148, 10)]
    public void Test_short_extension_generic_from_rømer_to_gas_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Rømer>()
            .To<Gas>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low for gas mark!")]
    [InlineData(78, "Temp too low for gas mark!")]
    [InlineData(149, "Temp too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too high for gas mark!")]
    public void Test_short_extension_from_rømer_to_gas_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromRømer()
            .ToGas());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low for gas mark!")]
    [InlineData(78, "Temp too low for gas mark!")]
    [InlineData(149, "Temp too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too high for gas mark!")]
    public void Test_short_extension_generic_from_rømer_to_gas_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Rømer>()
            .To<Gas>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
