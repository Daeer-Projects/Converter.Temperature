using System;
using Converter.Temperature.BaseTypes;

namespace Converter.Temperature.Extensions.To.Fahrenheit;

/// <summary>Converts short temperatures to Fahrenheit.</summary>
public static class ToShortExtensions
{
    /// <summary>Converts the input to Fahrenheit using integer rounding.</summary>
    /// <param name="input">The source temperature.</param>
    /// <returns>The Fahrenheit value as a short.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The temperature is outside the supported range.</exception>
    public static short ToFahrenheit(
        this ShortBase input)
    {
        return input.To<TemperatureTypes.Fahrenheit>();
    }
}
