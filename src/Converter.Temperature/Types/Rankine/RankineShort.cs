using Converter.Temperature.BaseTypes;

namespace Converter.Temperature.Types.Rankine;

/// <summary>A Rankine temperature with a <see langword="short" /> value.</summary>
public sealed class RankineShort : ShortBase
{
    /// <summary>Creates a Rankine temperature.</summary>
    /// <param name="temp">The Rankine value.</param>
    public RankineShort(
        short temp)
        : base(new RankineInt(temp)) { }
}
