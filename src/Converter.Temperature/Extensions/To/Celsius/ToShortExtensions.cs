using System;
using Converter.Temperature.BaseTypes;

namespace Converter.Temperature.Extensions.To.Celsius;

/// <summary>Converts short temperatures to Celsius.</summary>
public static class ToShortExtensions
{
    /// <summary>Converts the input to Celsius using integer rounding.</summary>
    /// <param name="input">The source temperature.</param>
    /// <returns>The Celsius value as a short.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The temperature is outside the supported range.</exception>
    public static short ToCelsius(
        this ShortBase input)
    {
        return input.To<TemperatureTypes.Celsius>();
    }
}
