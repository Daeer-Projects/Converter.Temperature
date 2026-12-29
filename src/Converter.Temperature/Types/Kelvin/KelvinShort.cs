using Converter.Temperature.BaseTypes;

namespace Converter.Temperature.Types.Kelvin;

/// <summary>A Kelvin temperature with a <see langword="short" /> value.</summary>
public sealed class KelvinShort : ShortBase
{
    /// <summary>Creates a Kelvin temperature.</summary>
    /// <param name="temp">The Kelvin value.</param>
    public KelvinShort(
        short temp)
        : base(new KelvinInt(temp)) { }
}
