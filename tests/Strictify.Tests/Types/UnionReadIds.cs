using System.Collections;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Tests.Types;

/// <summary>The ids that code reading the unions of the package OneOf compiles with under one rule.</summary>
public sealed class UnionReadIds(DiagnosticAnalyzer rule, string snippet) : IEnumerable<string>
{
    public IEnumerator<string> GetEnumerator() =>
        new ReportedIds(
            rule,
            [
                CSharpSyntaxTree.ParseText(snippet),
                CSharpSyntaxTree.ParseText(
                    """
                    using System;
                    namespace OneOf;
                    public interface IOneOf
                    {
                        object Value { get; }
                    }
                    public readonly struct OneOf<T0, T1> : IOneOf
                    {
                        public object Value => throw new NotSupportedException();
                        public bool IsT0 => throw new NotSupportedException();
                        public T0 AsT0 => throw new NotSupportedException();
                        public bool TryPickT0(out T0 value, out T1 remainder) => throw new NotSupportedException();
                        public TResult Match<TResult>(Func<T0, TResult> f0, Func<T1, TResult> f1) => throw new NotSupportedException();
                        public static implicit operator OneOf<T0, T1>(T0 value) => throw new NotSupportedException();
                    }
                    public readonly struct OneOf<T0, T1, T2> : IOneOf
                    {
                        public object Value => throw new NotSupportedException();
                    }
                    public class OneOfBase<T0, T1>(OneOf<T0, T1> input) : IOneOf
                    {
                        public OneOf<T0, T1> Input() => input;
                        public object Value => input.Value;
                        public bool IsT1 => throw new NotSupportedException();
                    }
                    """
                )
            ]
        ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
