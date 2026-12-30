using System;
using Converter.Temperature.BaseTypes;

namespace Converter.Temperature.Extensions.To.Réaumur;

/// <summary>Converts short temperatures to Réaumur.</summary>
public static class ToShortExtensions
{
    /// <summary>Converts the input to Réaumur using integer rounding.</summary>
    /// <param name="input">The source temperature.</param>
    /// <returns>The Réaumur value as a short.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The temperature is outside the supported range.</exception>
    public static short ToRéaumur(
        this ShortBase input)
    {
        return input.To<TemperatureTypes.Réaumur>();
    }
}
