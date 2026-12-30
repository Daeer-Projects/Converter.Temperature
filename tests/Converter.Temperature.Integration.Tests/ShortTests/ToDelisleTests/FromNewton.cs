using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Delisle;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToDelisleTests;

public class FromNewton
{
    [Theory]
    [InlineData(-7175, 32764)]
    [InlineData(-100, 605)]
    [InlineData(0, 150)]
    [InlineData(100, -305)]
    [InlineData(7242, short.MinValue)]
    public void Test_short_extension_from_newton_to_delisle_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromNewton()
            .ToDelisle();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(-7175, 32764)]
    [InlineData(-100, 605)]
    [InlineData(0, 150)]
    [InlineData(100, -305)]
    [InlineData(7242, short.MinValue)]
    public void Test_short_extension_generic_from_newton_to_delisle_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Newton>()
            .To<Delisle>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-7176, "Value out of range for type.")]
    [InlineData(7243, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_from_newton_to_delisle_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromNewton()
            .ToDelisle());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-7176, "Value out of range for type.")]
    [InlineData(7243, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_generic_from_newton_to_delisle_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Newton>()
            .To<Delisle>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
