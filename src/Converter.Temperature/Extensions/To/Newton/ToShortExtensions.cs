using System;
using Converter.Temperature.BaseTypes;

namespace Converter.Temperature.Extensions.To.Newton;

/// <summary>Converts short temperatures to Newton.</summary>
public static class ToShortExtensions
{
    /// <summary>Converts the input to Newton using integer rounding.</summary>
    /// <param name="input">The source temperature.</param>
    /// <returns>The Newton value as a short.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The temperature is outside the supported range.</exception>
    public static short ToNewton(
        this ShortBase input)
    {
        return input.To<TemperatureTypes.Newton>();
    }
}
