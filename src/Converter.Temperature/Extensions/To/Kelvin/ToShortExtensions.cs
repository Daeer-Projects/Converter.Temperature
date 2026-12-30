using System;
using Converter.Temperature.BaseTypes;

namespace Converter.Temperature.Extensions.To.Kelvin;

/// <summary>Converts short temperatures to Kelvin.</summary>
public static class ToShortExtensions
{
    /// <summary>Converts the input to Kelvin using integer rounding.</summary>
    /// <param name="input">The source temperature.</param>
    /// <returns>The Kelvin value as a short.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The temperature is outside the supported range.</exception>
    public static short ToKelvin(
        this ShortBase input)
    {
        return input.To<TemperatureTypes.Kelvin>();
    }
}
