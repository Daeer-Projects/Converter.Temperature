using System;
using Converter.Temperature.BaseTypes;
using Converter.Temperature.TemperatureTypes;

namespace Converter.Temperature.Extensions.To;

/// <summary>Converts a short temperature to the specified scale.</summary>
public static class ToShortExtensions
{
    /// <summary>Converts the temperature using the existing integer rounding rules.</summary>
    /// <typeparam name="TInput">The destination scale.</typeparam>
    /// <param name="input">The source temperature.</param>
    /// <returns>The rounded temperature as a short.</returns>
    /// <exception cref="ArgumentException">The scale is not supported.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The temperature is outside the supported range.</exception>
    public static short To<TInput>(
        this ShortBase input)
        where TInput : TemperatureBase
    {
        int result = input.Source.To<TInput>();
        if (result is < short.MinValue or > short.MaxValue)
        {
            throw new ArgumentOutOfRangeException(nameof(input), Constants.ValueOutOfRangeForType);
        }

        return (short)result;
    }
}
