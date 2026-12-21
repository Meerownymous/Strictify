using System;

namespace OneOf;

/// <summary>What every union of the package implements.</summary>
public interface IOneOf
{
    /// <summary>The place of the value among the cases.</summary>
    int Index();
}

/// <summary>The base class of a union that has a name of its own.</summary>
public abstract class OneOfBase<T0, T1>(OneOf<T0, T1> input) : IOneOf
{
    public int Index() => input.IsT0 ? 0 : 1;

    public object Value => input.Value;
}

/// <summary>One of two values, with the members of the package OneOf.</summary>
public readonly struct OneOf<T0, T1>
{
    public object Value => throw new NotSupportedException();

    public bool IsT0 => throw new NotSupportedException();

    public bool IsT1 => throw new NotSupportedException();

    public T0 AsT0 => throw new NotSupportedException();

    public T1 AsT1 => throw new NotSupportedException();

    public bool TryPickT0(out T0 value, out T1 remainder) => throw new NotSupportedException();

    public TResult Match<TResult>(Func<T0, TResult> f0, Func<T1, TResult> f1) => throw new NotSupportedException();

    public static implicit operator OneOf<T0, T1>(T0 value) => throw new NotSupportedException();

    public static implicit operator OneOf<T0, T1>(T1 value) => throw new NotSupportedException();
}
