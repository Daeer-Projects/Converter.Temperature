using Converter.Temperature.BaseTypes;

namespace Converter.Temperature.Types.Delisle;

/// <summary>A Delisle temperature with a <see langword="short" /> value.</summary>
public sealed class DelisleShort : ShortBase
{
    /// <summary>Creates a Delisle temperature.</summary>
    /// <param name="temp">The Delisle value.</param>
    public DelisleShort(
        short temp)
        : base(new DelisleInt(temp)) { }
}
