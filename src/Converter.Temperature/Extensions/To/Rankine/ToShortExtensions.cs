using System;
using Converter.Temperature.BaseTypes;

namespace Converter.Temperature.Extensions.To.Rankine;

/// <summary>Converts short temperatures to Rankine.</summary>
public static class ToShortExtensions
{
    /// <summary>Converts the input to Rankine using integer rounding.</summary>
    /// <param name="input">The source temperature.</param>
    /// <returns>The Rankine value as a short.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The temperature is outside the supported range.</exception>
    public static short ToRankine(
        this ShortBase input)
    {
        return input.To<TemperatureTypes.Rankine>();
    }
}
