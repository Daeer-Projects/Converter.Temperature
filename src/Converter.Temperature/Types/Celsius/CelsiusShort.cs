using Converter.Temperature.BaseTypes;

namespace Converter.Temperature.Types.Celsius;

/// <summary>A Celsius temperature with a <see langword="short" /> value.</summary>
public sealed class CelsiusShort : ShortBase
{
    /// <summary>Creates a Celsius temperature.</summary>
    /// <param name="temp">The Celsius value.</param>
    public CelsiusShort(
        short temp)
        : base(new CelsiusInt(temp)) { }
}
