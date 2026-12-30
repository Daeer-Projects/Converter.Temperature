using System;
using System.Globalization;

namespace Converter.Temperature.Extensions.To.Helpers;

internal static class ToExtensionHelpers
{
    /// <summary>
    ///     Doubles at or above this size have no fractional part, so rounding does not change them.
    /// </summary>
    private const double RoundingLimit = 1e16d;

    private static readonly double[] PowersOfTen =
    [
        1e0, 1e1, 1e2, 1e3, 1e4, 1e5, 1e6, 1e7, 1e8, 1e9, 1e10, 1e11, 1e12, 1e13, 1e14, 1e15
    ];

    internal static double Rounder(
        double input,
        int fractionalCount = -1)
    {
        return fractionalCount < 0 ? input : RoundScaled(input, fractionalCount);
    }

    internal static float Rounder(
        float input,
        int fractionalCount = -1)
    {
        if (fractionalCount < 0)
        {
            return input;
        }

        return (float)RoundScaled(input, fractionalCount);
    }

    internal static string Parser(
        string temp,
        Func<double, double> methodToParse,
        int fractionalCount)
    {
        string convertedTemp = string.Empty;
        if (double.TryParse(temp.AsSpan(), out double inputAsDouble))
        {
            convertedTemp = Rounder(methodToParse(inputAsDouble), fractionalCount)
                .ToString(CultureInfo.InvariantCulture);
        }

        return convertedTemp;
    }

    /// <summary>
    ///     Rounds by scaling the value, so that every target framework returns the same result.
    /// </summary>
    /// <remarks>
    ///     From .NET 11, <see cref="Math.Round(double, int)" /> rounds the exact binary value instead. For example,
    ///     273.15 is stored slightly below 273.15, so it rounds to 273.1 on .NET 11 but to 273.2 on .NET 10.
    /// </remarks>
    /// <param name="input"> The value to round. </param>
    /// <param name="fractionalCount"> The count of fractional digits, from 0 to 15. </param>
    /// <exception cref="ArgumentOutOfRangeException"> If the fractional count is more than 15. </exception>
    /// <returns>
    ///     The rounded value.
    /// </returns>
    private static double RoundScaled(
        double input,
        int fractionalCount)
    {
        if (fractionalCount >= PowersOfTen.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(fractionalCount), Constants.FractionalCountOutOfRange);
        }

        if (!(Math.Abs(input) < RoundingLimit))
        {
            return input;
        }

        double powerOfTen = PowersOfTen[fractionalCount];
        return Math.Round(input * powerOfTen) / powerOfTen;
    }
}
