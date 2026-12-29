using System;
using Converter.Temperature.BaseTypes;
using Converter.Temperature.Extensions.From;
using Converter.Temperature.Extensions.To;
using Converter.Temperature.Extensions.To.Celsius;
using Converter.Temperature.Extensions.To.Delisle;
using Converter.Temperature.Extensions.To.Fahrenheit;
using Converter.Temperature.Extensions.To.Gas;
using Converter.Temperature.Extensions.To.Kelvin;
using Converter.Temperature.Extensions.To.Newton;
using Converter.Temperature.Extensions.To.Rankine;
using Converter.Temperature.Extensions.To.Réaumur;
using Converter.Temperature.Extensions.To.Rømer;
using Converter.Temperature.TemperatureTypes;
using FluentAssertions;
using Xunit;

namespace Converter.Temperature.Tests.Extensions;

public sealed class ShortExtensionTests
{
    [Fact]
    public void Test_short_extensions_match_integer_rounding_for_each_scale()
    {
        // Choose inputs near 180 Celsius so every conversion to a gas mark is valid.
        CheckScale<Celsius>(180, ((short)180).FromCelsius());
        CheckScale<Fahrenheit>(356, ((short)356).FromFahrenheit());
        CheckScale<Kelvin>(453, ((short)453).FromKelvin());
        CheckScale<Gas>(3, ((short)3).FromGas());
        CheckScale<Rankine>(816, ((short)816).FromRankine());
        CheckScale<Rømer>(102, ((short)102).FromRømer());
        CheckScale<Delisle>(-120, ((short)-120).FromDelisle());
        CheckScale<Newton>(59, ((short)59).FromNewton());
        CheckScale<Réaumur>(144, ((short)144).FromRéaumur());
    }

    private static void CheckScale<TScale>(
        short value,
        ShortBase named)
        where TScale : TemperatureBase
    {
        ShortBase generic = value.From<TScale>();
        IntBase expected = ((int)value).From<TScale>();

        generic.Should().BeOfType(named.GetType());
        named.Temperature.Should().Be(value);
        named.ToCelsius().Should().Be((short)expected.To<Celsius>());
        named.ToFahrenheit().Should().Be((short)expected.To<Fahrenheit>());
        named.ToKelvin().Should().Be((short)expected.To<Kelvin>());
        named.ToGas().Should().Be((short)expected.To<Gas>());
        named.ToRankine().Should().Be((short)expected.To<Rankine>());
        named.ToRømer().Should().Be((short)expected.To<Rømer>());
        named.ToDelisle().Should().Be((short)expected.To<Delisle>());
        named.ToNewton().Should().Be((short)expected.To<Newton>());
        named.ToRéaumur().Should().Be((short)expected.To<Réaumur>());
    }

    [Theory]
    [InlineData(18186, short.MaxValue)]
    [InlineData(-18222, short.MinValue)]
    [InlineData(100, 212)]
    public void Test_short_fahrenheit_conversion_returns_rounded_value(
        short input,
        short expected)
    {
        short named = input.FromCelsius().ToFahrenheit();
        short generic = input.From<Celsius>().To<Fahrenheit>();

        named.Should().Be(expected);
        generic.Should().Be(expected);
    }

    [Theory]
    [InlineData(18187)]
    [InlineData(-18223)]
    public void Test_short_fahrenheit_conversion_rejects_overflow(
        short input)
    {
        Action convert = () => input.FromCelsius().ToFahrenheit();

        convert.Should().Throw<ArgumentOutOfRangeException>()
            .WithMessage(Constants.ValueOutOfRangeForType + "*");
    }

    [Fact]
    public void Test_invalid_short_gas_mark_is_rejected()
    {
        const short input = 11;

        Action convert = () => input.From<Gas>().To<Celsius>();

        convert.Should().Throw<ArgumentOutOfRangeException>()
            .WithMessage(Constants.TemperatureOutOfRangeError + "*");
    }
}
