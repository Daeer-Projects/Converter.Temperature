using Converter.Temperature.BaseTypes;

namespace Converter.Temperature.Types.Rømer;

/// <summary>A Rømer temperature with a <see langword="short" /> value.</summary>
public sealed class RømerShort : ShortBase
{
    /// <summary>Creates a Rømer temperature.</summary>
    /// <param name="temp">The Rømer value.</param>
    public RømerShort(
        short temp)
        : base(new RømerInt(temp)) { }
}
