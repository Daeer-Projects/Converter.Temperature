using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Kelvin;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToKelvinTests;

public class FromRømer
{
    [Theory]
    [InlineData(-17339, short.MinValue)]
    [InlineData(-100, 68)]
    [InlineData(0, 259)]
    [InlineData(100, 449)]
    [InlineData(17067, short.MaxValue)]
    public void Test_short_extension_from_rømer_to_kelvin_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromRømer()
            .ToKelvin();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(-17339, short.MinValue)]
    [InlineData(-100, 68)]
    [InlineData(0, 259)]
    [InlineData(100, 449)]
    [InlineData(17067, short.MaxValue)]
    public void Test_short_extension_generic_from_rømer_to_kelvin_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Rømer>()
            .To<Kelvin>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-17340, "Value out of range for type.")]
    [InlineData(17068, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_from_rømer_to_kelvin_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromRømer()
            .ToKelvin());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-17340, "Value out of range for type.")]
    [InlineData(17068, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_generic_from_rømer_to_kelvin_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Rømer>()
            .To<Kelvin>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
