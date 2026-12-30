using Converter.Temperature.BaseTypes;

namespace Converter.Temperature.Types.Fahrenheit;

/// <summary>A Fahrenheit temperature with a <see langword="short" /> value.</summary>
public sealed class FahrenheitShort : ShortBase
{
    /// <summary>Creates a Fahrenheit temperature.</summary>
    /// <param name="temp">The Fahrenheit value.</param>
    public FahrenheitShort(
        short temp)
        : base(new FahrenheitInt(temp)) { }
}
