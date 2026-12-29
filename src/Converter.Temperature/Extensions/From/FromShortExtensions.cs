using System;
using Converter.Temperature.BaseTypes;
using Converter.Temperature.TemperatureTypes;
using Converter.Temperature.Types.Celsius;
using Converter.Temperature.Types.Delisle;
using Converter.Temperature.Types.Fahrenheit;
using Converter.Temperature.Types.Gas;
using Converter.Temperature.Types.Kelvin;
using Converter.Temperature.Types.Newton;
using Converter.Temperature.Types.Rankine;
using Converter.Temperature.Types.Réaumur;
using Converter.Temperature.Types.Rømer;

namespace Converter.Temperature.Extensions.From;

/// <summary>Sets the source scale for short temperatures.</summary>
public static class FromShortExtensions
{
    /// <summary>Uses Celsius as the source scale.</summary>
    /// <param name="input">The Celsius value.</param>
    /// <returns>The input as a Celsius temperature.</returns>
    public static CelsiusShort FromCelsius(
        this short input)
    {
        return new CelsiusShort(input);
    }

    /// <summary>Uses Fahrenheit as the source scale.</summary>
    /// <param name="input">The Fahrenheit value.</param>
    /// <returns>The input as a Fahrenheit temperature.</returns>
    public static FahrenheitShort FromFahrenheit(
        this short input)
    {
        return new FahrenheitShort(input);
    }

    /// <summary>Uses Kelvin as the source scale.</summary>
    /// <param name="input">The Kelvin value.</param>
    /// <returns>The input as a Kelvin temperature.</returns>
    public static KelvinShort FromKelvin(
        this short input)
    {
        return new KelvinShort(input);
    }

    /// <summary>Uses Gas as the source scale.</summary>
    /// <param name="input">The Gas value.</param>
    /// <returns>The input as a Gas temperature.</returns>
    public static GasShort FromGas(
        this short input)
    {
        return new GasShort(input);
    }

    /// <summary>Uses Rankine as the source scale.</summary>
    /// <param name="input">The Rankine value.</param>
    /// <returns>The input as a Rankine temperature.</returns>
    public static RankineShort FromRankine(
        this short input)
    {
        return new RankineShort(input);
    }

    /// <summary>Uses Rømer as the source scale.</summary>
    /// <param name="input">The Rømer value.</param>
    /// <returns>The input as a Rømer temperature.</returns>
    public static RømerShort FromRømer(
        this short input)
    {
        return new RømerShort(input);
    }

    /// <summary>Uses Delisle as the source scale.</summary>
    /// <param name="input">The Delisle value.</param>
    /// <returns>The input as a Delisle temperature.</returns>
    public static DelisleShort FromDelisle(
        this short input)
    {
        return new DelisleShort(input);
    }

    /// <summary>Uses Newton as the source scale.</summary>
    /// <param name="input">The Newton value.</param>
    /// <returns>The input as a Newton temperature.</returns>
    public static NewtonShort FromNewton(
        this short input)
    {
        return new NewtonShort(input);
    }

    /// <summary>Uses Réaumur as the source scale.</summary>
    /// <param name="input">The Réaumur value.</param>
    /// <returns>The input as a Réaumur temperature.</returns>
    public static RéaumurShort FromRéaumur(
        this short input)
    {
        return new RéaumurShort(input);
    }

    /// <summary>Uses the specified source scale.</summary>
    /// <typeparam name="TInput">The source scale.</typeparam>
    /// <param name="input">The temperature value.</param>
    /// <returns>The input in the specified scale.</returns>
    /// <exception cref="ArgumentException">The scale is not supported.</exception>
    public static ShortBase From<TInput>(
        this short input)
        where TInput : TemperatureBase
    {
        return typeof(TInput).Name switch
        {
            nameof(Celsius) => input.FromCelsius(),
            nameof(Fahrenheit) => input.FromFahrenheit(),
            nameof(Kelvin) => input.FromKelvin(),
            nameof(Gas) => input.FromGas(),
            nameof(Rankine) => input.FromRankine(),
            nameof(Rømer) => input.FromRømer(),
            nameof(Delisle) => input.FromDelisle(),
            nameof(Newton) => input.FromNewton(),
            nameof(Réaumur) => input.FromRéaumur(),
            _ => throw new ArgumentException($"Invalid type: {typeof(TInput).Name}")
        };
    }
}
