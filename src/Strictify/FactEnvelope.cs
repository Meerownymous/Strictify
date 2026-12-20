using System;

namespace Strictify;

/// <summary>A fact that holds where the given function answers true.</summary>
public abstract class FactEnvelope(Func<bool> holds) : IFact
{
    public FactEnvelope(IFact inner) : this(inner.Holds) { }

    public bool Holds() => holds();
}
