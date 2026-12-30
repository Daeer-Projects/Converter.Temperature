using System;
using Converter.Temperature.BaseTypes;

namespace Converter.Temperature.Extensions.To.Rømer;

/// <summary>Converts short temperatures to Rømer.</summary>
public static class ToShortExtensions
{
    /// <summary>Converts the input to Rømer using integer rounding.</summary>
    /// <param name="input">The source temperature.</param>
    /// <returns>The Rømer value as a short.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The temperature is outside the supported range.</exception>
    public static short ToRømer(
        this ShortBase input)
    {
        return input.To<TemperatureTypes.Rømer>();
    }
}
