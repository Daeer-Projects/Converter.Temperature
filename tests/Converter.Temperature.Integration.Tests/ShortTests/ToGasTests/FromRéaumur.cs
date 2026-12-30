using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Gas;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToGasTests;

public class FromRéaumur
{
    [Theory]
    [InlineData(108, 1)]
    [InlineData(115, 1)]
    [InlineData(116, 2)]
    [InlineData(123, 2)]
    [InlineData(124, 3)]
    [InlineData(139, 3)]
    [InlineData(140, 4)]
    [InlineData(147, 4)]
    [InlineData(148, 5)]
    [InlineData(155, 5)]
    [InlineData(156, 6)]
    [InlineData(167, 6)]
    [InlineData(168, 7)]
    [InlineData(179, 7)]
    [InlineData(180, 8)]
    [InlineData(187, 8)]
    [InlineData(188, 9)]
    [InlineData(195, 9)]
    [InlineData(196, 10)]
    [InlineData(215, 10)]
    public void Test_short_extension_from_réaumur_to_gas_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromRéaumur()
            .ToGas();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(108, 1)]
    [InlineData(115, 1)]
    [InlineData(116, 2)]
    [InlineData(123, 2)]
    [InlineData(124, 3)]
    [InlineData(139, 3)]
    [InlineData(140, 4)]
    [InlineData(147, 4)]
    [InlineData(148, 5)]
    [InlineData(155, 5)]
    [InlineData(156, 6)]
    [InlineData(167, 6)]
    [InlineData(168, 7)]
    [InlineData(179, 7)]
    [InlineData(180, 8)]
    [InlineData(187, 8)]
    [InlineData(188, 9)]
    [InlineData(195, 9)]
    [InlineData(196, 10)]
    [InlineData(215, 10)]
    public void Test_short_extension_generic_from_réaumur_to_gas_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Réaumur>()
            .To<Gas>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low for gas mark!")]
    [InlineData(107, "Temp too low for gas mark!")]
    [InlineData(216, "Temp too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too high for gas mark!")]
    public void Test_short_extension_from_réaumur_to_gas_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromRéaumur()
            .ToGas());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Temp too low for gas mark!")]
    [InlineData(107, "Temp too low for gas mark!")]
    [InlineData(216, "Temp too high for gas mark!")]
    [InlineData(short.MaxValue, "Temp too high for gas mark!")]
    public void Test_short_extension_generic_from_réaumur_to_gas_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Réaumur>()
            .To<Gas>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
