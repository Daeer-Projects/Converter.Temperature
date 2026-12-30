using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Rankine;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToRankineTests;

public class FromNewton
{
    [Theory]
    [InlineData(-6097, -32765)]
    [InlineData(-100, -54)]
    [InlineData(0, 492)]
    [InlineData(100, 1037)]
    [InlineData(5917, 32766)]
    public void Test_short_extension_from_newton_to_rankine_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromNewton()
            .ToRankine();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(-6097, -32765)]
    [InlineData(-100, -54)]
    [InlineData(0, 492)]
    [InlineData(100, 1037)]
    [InlineData(5917, 32766)]
    public void Test_short_extension_generic_from_newton_to_rankine_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Newton>()
            .To<Rankine>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-6098, "Value out of range for type.")]
    [InlineData(5918, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_from_newton_to_rankine_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromNewton()
            .ToRankine());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-6098, "Value out of range for type.")]
    [InlineData(5918, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_generic_from_newton_to_rankine_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Newton>()
            .To<Rankine>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
