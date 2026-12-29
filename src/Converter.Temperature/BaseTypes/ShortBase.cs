namespace Converter.Temperature.BaseTypes;

/// <summary>A temperature represented by a signed 16-bit integer.</summary>
public abstract class ShortBase : TypeBase<short>
{
    /// <summary>Wraps a short input in its scale's existing integer converter.</summary>
    /// <param name="source">The input widened to an integer of the same scale.</param>
    private protected ShortBase(
        IntBase source)
    {
        Source = source;
    }

    /// <summary>Gets the integer representation used for conversions.</summary>
    internal IntBase Source { get; }

    /// <inheritdoc />
    public override short Temperature => (short)Source.Temperature;
}
