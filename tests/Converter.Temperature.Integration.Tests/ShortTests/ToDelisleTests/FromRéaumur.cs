using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Delisle;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToDelisleTests;

public class FromRéaumur
{
    [Theory]
    [InlineData(-17395, 32766)]
    [InlineData(-100, 338)]
    [InlineData(-4, 158)]
    [InlineData(0, 150)]
    [InlineData(4, 143)]
    [InlineData(100, -38)]
    [InlineData(17556, short.MinValue)]
    public void Test_short_extension_from_réaumur_to_delisle_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromRéaumur()
            .ToDelisle();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(-17395, 32766)]
    [InlineData(-100, 338)]
    [InlineData(-4, 158)]
    [InlineData(0, 150)]
    [InlineData(4, 143)]
    [InlineData(100, -38)]
    [InlineData(17556, short.MinValue)]
    public void Test_short_extension_generic_from_réaumur_to_delisle_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Réaumur>()
            .To<Delisle>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-17396, "Value out of range for type.")]
    [InlineData(17557, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_from_réaumur_to_delisle_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromRéaumur()
            .ToDelisle());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-17396, "Value out of range for type.")]
    [InlineData(17557, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_generic_from_réaumur_to_delisle_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Réaumur>()
            .To<Delisle>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
