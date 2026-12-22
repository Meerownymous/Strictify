using System;

namespace Strictify;

/// <summary>A value that the given function gives.</summary>
public abstract class ScalarEnvelope<T>(Func<T> value) : IScalar<T>
{
    public ScalarEnvelope(IScalar<T> inner) : this(inner.Value) { }

    public T Value() => value();
}
