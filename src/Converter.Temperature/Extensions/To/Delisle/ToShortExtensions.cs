using System;
using Converter.Temperature.BaseTypes;

namespace Converter.Temperature.Extensions.To.Delisle;

/// <summary>Converts short temperatures to Delisle.</summary>
public static class ToShortExtensions
{
    /// <summary>Converts the input to Delisle using integer rounding.</summary>
    /// <param name="input">The source temperature.</param>
    /// <returns>The Delisle value as a short.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The temperature is outside the supported range.</exception>
    public static short ToDelisle(
        this ShortBase input)
    {
        return input.To<TemperatureTypes.Delisle>();
    }
}
