using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Rankine;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToRankineTests;

public class FromKelvin
{
    [Theory]
    [InlineData(-18204, -32767)]
    [InlineData(-100, -180)]
    [InlineData(0, 0)]
    [InlineData(100, 180)]
    [InlineData(18204, short.MaxValue)]
    public void Test_short_extension_from_kelvin_to_rankine_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromKelvin()
            .ToRankine();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(-18204, -32767)]
    [InlineData(-100, -180)]
    [InlineData(0, 0)]
    [InlineData(100, 180)]
    [InlineData(18204, short.MaxValue)]
    public void Test_short_extension_generic_from_kelvin_to_rankine_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Kelvin>()
            .To<Rankine>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-18205, "Value out of range for type.")]
    [InlineData(18205, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_from_kelvin_to_rankine_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromKelvin()
            .ToRankine());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-18205, "Value out of range for type.")]
    [InlineData(18205, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_generic_from_kelvin_to_rankine_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Kelvin>()
            .To<Rankine>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
