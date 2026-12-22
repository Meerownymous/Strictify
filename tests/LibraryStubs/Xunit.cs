using System;
using System.Collections.Generic;

namespace Xunit;

/// <summary>The mark of a test.</summary>
[AttributeUsage(AttributeTargets.Method)]
public class FactAttribute : Attribute;

/// <summary>The mark of a test that runs once for each row of its data.</summary>
[AttributeUsage(AttributeTargets.Method)]
public class TheoryAttribute : FactAttribute;

/// <summary>One row of data for a theory.</summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class InlineDataAttribute(params object[] data) : Attribute
{
    public object[] Data() => data;
}

/// <summary>The assertions of xunit, which state their signature and check nothing.</summary>
public static class Assert
{
    public static void True(bool condition) { }

    public static void False(bool condition) { }

    public static void Equal<T>(T expected, T actual) { }

    public static void Empty<T>(IEnumerable<T> collection) { }

    public static T Single<T>(IEnumerable<T> collection) => throw new NotSupportedException();

    public static T Throws<T>(Action testCode) where T : Exception => throw new NotSupportedException();

    public static void All<T>(IEnumerable<T> collection, Action<T> action) { }

    public static void Multiple(params Action[] checks) { }
}
