using Converter.Temperature.BaseTypes;

namespace Converter.Temperature.Types.Gas;

/// <summary>A Gas temperature with a <see langword="short" /> value.</summary>
public sealed class GasShort : ShortBase
{
    /// <summary>Creates a Gas temperature.</summary>
    /// <param name="temp">The Gas value.</param>
    public GasShort(
        short temp)
        : base(new GasInt(temp)) { }
}
