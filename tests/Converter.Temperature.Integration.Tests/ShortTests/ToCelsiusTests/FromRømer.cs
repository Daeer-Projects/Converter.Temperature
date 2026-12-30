using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Celsius;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToCelsiusTests;

public class FromRømer
{
    [Theory]
    [InlineData(-17195, -32767)]
    [InlineData(-100, -205)]
    [InlineData(0, -14)]
    [InlineData(100, 176)]
    [InlineData(17210, short.MaxValue)]
    public void Test_short_extension_from_rømer_to_celsius_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromRømer()
            .ToCelsius();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(-17195, -32767)]
    [InlineData(-100, -205)]
    [InlineData(0, -14)]
    [InlineData(100, 176)]
    [InlineData(17210, short.MaxValue)]
    public void Test_short_extension_generic_from_rømer_to_celsius_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Rømer>()
            .To<Celsius>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-17196, "Value out of range for type.")]
    [InlineData(17211, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_from_rømer_to_celsius_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromRømer()
            .ToCelsius());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-17196, "Value out of range for type.")]
    [InlineData(17211, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_generic_from_rømer_to_celsius_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Rømer>()
            .To<Celsius>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
