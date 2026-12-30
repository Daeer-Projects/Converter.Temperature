using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Delisle;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToDelisleTests;

public class FromKelvin
{
    [Theory]
    [InlineData(-21471, 32766)]
    [InlineData(-100, 710)]
    [InlineData(0, 560)]
    [InlineData(100, 410)]
    [InlineData(22218, -32767)]
    public void Test_short_extension_from_kelvin_to_delisle_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromKelvin()
            .ToDelisle();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(-21471, 32766)]
    [InlineData(-100, 710)]
    [InlineData(0, 560)]
    [InlineData(100, 410)]
    [InlineData(22218, -32767)]
    public void Test_short_extension_generic_from_kelvin_to_delisle_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Kelvin>()
            .To<Delisle>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-21472, "Value out of range for type.")]
    [InlineData(22219, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_from_kelvin_to_delisle_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromKelvin()
            .ToDelisle());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-21472, "Value out of range for type.")]
    [InlineData(22219, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_generic_from_kelvin_to_delisle_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Kelvin>()
            .To<Delisle>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
