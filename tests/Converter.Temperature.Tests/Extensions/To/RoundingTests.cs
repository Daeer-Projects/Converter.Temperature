using System;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To.Kelvin;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Tests.Extensions.To;

public sealed class RoundingTests
{
    [Theory]
    [InlineData(0d, 1, 273.2d)]
    [InlineData(200d, 1, 473.2d)]
    [InlineData(-546.3d, 1, -273.2d)]
    [InlineData(0d, 15, 273.15d)]
    [InlineData(1e16d, 1, 1.0000000000000274e16d)]
    public void Test_to_kelvin_with_fractional_count_returns_same_value_on_all_frameworks(
        double value,
        int fractionalCount,
        double expected)
    {
        // Arrange.
        // Act.
        double result = value.FromCelsius()
            .ToKelvin(fractionalCount);

        // Assert.
        result.Should()
            .Be(expected);
    }

    [Fact]
    public void Test_to_kelvin_from_double_with_fractional_count_above_fifteen_throws_exception()
    {
        // Arrange.
        // Act.
        Action act = () => 0d.FromCelsius()
            .ToKelvin(16);

        // Assert.
        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithMessage($"{Constants.FractionalCountOutOfRange}*");
    }

    [Fact]
    public void Test_to_kelvin_from_float_with_fractional_count_above_fifteen_throws_exception()
    {
        // Arrange.
        // Act.
        Action act = () => 0f.FromCelsius()
            .ToKelvin(16);

        // Assert.
        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithMessage($"{Constants.FractionalCountOutOfRange}*");
    }
}
