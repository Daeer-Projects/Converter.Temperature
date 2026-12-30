using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Rømer;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Integration.Tests.ShortTests.ToRømerTests;

public class FromNewton
{
    [Theory]
    [InlineData(-20602, short.MinValue)]
    [InlineData(-100, -152)]
    [InlineData(-22, -28)]
    [InlineData(0, 8)]
    [InlineData(22, 43)]
    [InlineData(100, 167)]
    [InlineData(20591, 32766)]
    public void Test_short_extension_from_newton_to_rømer_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.FromNewton()
            .ToRømer();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(-20602, short.MinValue)]
    [InlineData(-100, -152)]
    [InlineData(-22, -28)]
    [InlineData(0, 8)]
    [InlineData(22, 43)]
    [InlineData(100, 167)]
    [InlineData(20591, 32766)]
    public void Test_short_extension_generic_from_newton_to_rømer_returns_correct_short_value(
        short value,
        short expected)
    {
        // Arrange.
        // Act.
        short result = value.From<Newton>()
            .To<Rømer>();

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-20603, "Value out of range for type.")]
    [InlineData(20592, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_from_newton_to_rømer_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.FromNewton()
            .ToRømer());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }

    [Theory]
    [InlineData(short.MinValue, "Value out of range for type.")]
    [InlineData(-20603, "Value out of range for type.")]
    [InlineData(20592, "Value out of range for type.")]
    [InlineData(short.MaxValue, "Value out of range for type.")]
    public void Test_short_extension_generic_from_newton_to_rømer_with_invalid_value_throws_exception(
        short value,
        string expectedError)
    {
        // Arrange.
        // Act.
        ArgumentOutOfRangeException result = Assert.Throws<ArgumentOutOfRangeException>(() => value.From<Newton>()
            .To<Rømer>());

        // Assert.
        result.Message.Should()
            .Contain(expectedError);
    }
}
