using System;
using Converter.Temperature.BaseTypes;

namespace Converter.Temperature.Extensions.To.Gas;

/// <summary>Converts short temperatures to Gas.</summary>
public static class ToShortExtensions
{
    /// <summary>Converts the input to Gas using integer rounding.</summary>
    /// <param name="input">The source temperature.</param>
    /// <returns>The Gas value as a short.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The temperature is outside the supported range.</exception>
    public static short ToGas(
        this ShortBase input)
    {
        return input.To<TemperatureTypes.Gas>();
    }
}
