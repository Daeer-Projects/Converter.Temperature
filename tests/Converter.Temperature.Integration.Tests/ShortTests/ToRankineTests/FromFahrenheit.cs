using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Rankine;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToRankineTests;

public class FromFahrenheit
{
    [Theory]
    [InlineData(short.MinValue, -32308)]
    [InlineData(-100, 360)]
    [InlineData(0, 460)]
    [InlineData(100, 560)]
    [InlineData(32307, short.MaxValue)]
    public void Test_short_extension_from_fahrenheit_to_rankine_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromFahrenheit()
            .ToRankine();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, -32308)]
    [InlineData(-100, 360)]
    [InlineData(0, 460)]
    [InlineData(100, 560)]
    [InlineData(32307, short.MaxValue)]
    public void Test_short_extension_generic_from_fahrenheit_to_rankine_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Fahrenheit>()
            .To<Rankine>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(32308, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_from_fahrenheit_to_rankine_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromFahrenheit()
            .ToRankine());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(32308, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_generic_from_fahrenheit_to_rankine_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Fahrenheit>()
            .To<Rankine>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
