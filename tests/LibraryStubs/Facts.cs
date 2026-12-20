using System;

namespace Facts;

/// <summary>An interface that a package delivers together with its envelope.</summary>
public interface IFact
{
    /// <summary>Whether the fact holds.</summary>
    bool Holds();
}

/// <summary>The envelope that the package delivers for its interface.</summary>
public abstract class FactEnvelope(Func<bool> holds) : IFact
{
    public bool Holds() => holds();
}

/// <summary>A class that the package delivers.</summary>
public sealed class AlwaysTrue() : FactEnvelope(() => true);
