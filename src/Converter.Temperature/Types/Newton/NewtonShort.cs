using Converter.Temperature.BaseTypes;

namespace Converter.Temperature.Types.Newton;

/// <summary>A Newton temperature with a <see langword="short" /> value.</summary>
public sealed class NewtonShort : ShortBase
{
    /// <summary>Creates a Newton temperature.</summary>
    /// <param name="temp">The Newton value.</param>
    public NewtonShort(
        short temp)
        : base(new NewtonInt(temp)) { }
}
