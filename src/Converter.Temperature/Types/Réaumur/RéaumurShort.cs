using Converter.Temperature.BaseTypes;

namespace Converter.Temperature.Types.Réaumur;

/// <summary>A Réaumur temperature with a <see langword="short" /> value.</summary>
public sealed class RéaumurShort : ShortBase
{
    /// <summary>Creates a Réaumur temperature.</summary>
    /// <param name="temp">The Réaumur value.</param>
    public RéaumurShort(
        short temp)
        : base(new RéaumurInt(temp)) { }
}
