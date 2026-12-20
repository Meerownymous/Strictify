using Microsoft.CodeAnalysis;
using Strictify.Flow;
using Xunit;

namespace Strictify.Tests.Flow;

public sealed class SingleUseLocalRuleTests
{
    [Theory]
    [InlineData("public class Invoice { public int Total() { var net = 36; return net; } }")]
    [InlineData("public class Invoice { public int Total() { int net = 36; return net + 1; } }")]
    [InlineData("public class Invoice { public int Total(bool paid) { if (paid) { var net = 36; return net; } return 0; } }")]
    [InlineData("public class Invoice { public async System.Threading.Tasks.Task<int> Total(System.Threading.Tasks.Task<int> net) { var counted = await net; return counted + 1; } }")]
    [InlineData("public class Invoice { public int Total(int[] parts) { var all = parts; foreach (var part in all) return part; return 0; } }")]
    [InlineData("public class Invoice { public int Total(bool paid) { var net = 36; return paid ? net : 0; } }")]
    [InlineData("public class Invoice { public int Total(int[] parts) { var first = parts[0]; return Sum(first); } private static int Sum(params int[] parts) => parts.Length; }")]
    [InlineData("public class Invoice { public int Total() { var net = Sum(1); return Sum(net, Sum(2)); } private static int Sum(params int[] parts) => parts.Length; }")]
    [InlineData("public class Invoice { public int Total() { var net = new int[3]; return Sum(Sum(1), net.Length); } private static int Sum(params int[] parts) => parts.Length; }")]
    [InlineData("public class Invoice { public string Total() { var net = Sum(1); return $\"{net}\"; } private static int Sum(params int[] parts) => parts.Length; }")]
    [InlineData("public class Invoice { public int Total() { var net = 36; System.Func<int> tax = () => Sum(1); return net + tax() + tax(); } private static int Sum(params int[] parts) => parts.Length; }")]
    [InlineData("public class Invoice { public int Total(int kind) { switch (kind) { case 1: var net = Sum(1); return Sum(net); default: return 0; } } private static int Sum(params int[] parts) => parts.Length; }")]
    [InlineData("public class Invoice { public bool Total(int net) { var old = net; return Taxed(ref net, old); } private static bool Taxed(ref int net, int old) => ++net > old; }")]
    [InlineData("public class Invoice { public (bool, int, int) Total(string text, int net) { var old = net; return (int.TryParse(text, out var tax), old, tax); } }")]
    [InlineData("public class Invoice { public string Total() { var net = new System.Text.StringBuilder(); return net.ToString(); } }")]
    public void Rule_ReportsALocalThatCouldBeWrittenWhereItIsRead(string snippet) =>
        Assert.Equal(
            ["STRICT3002"],
            new ReportedIds(new SingleUseLocalRule(), snippet)
        );

    [Fact]
    public void Rule_ReportsEachOfTwoLocals() =>
        Assert.Equal(
            ["STRICT3002", "STRICT3002"],
            new ReportedIds(
                new SingleUseLocalRule(),
                "public class Invoice { public int Total() { var net = 36; var tax = 12; return net * tax; } }"
            )
        );

    [Theory]
    [InlineData("public class Invoice { public int Total() { var net = 36; return net + net; } }")]
    [InlineData("public class Invoice { public int Total() { var net = 36; net = 37; return net; } }")]
    [InlineData("public class Invoice { public int Total() { var net = 36; return 1; } }")]
    [InlineData("public class Invoice { public int Total() { const int NET = 36; return NET; } }")]
    [InlineData("public class Invoice { public long Total() { using var stream = new System.IO.MemoryStream(); return stream.Length; } }")]
    [InlineData("public class Invoice { public int Total(string text) { int.TryParse(text, out var net); return net; } }")]
    [InlineData("public class Invoice { public int Total() { var total = 0; foreach (var part in new[] { 1, 2 }) total += part; return total; } }")]
    [InlineData("public class Invoice { public System.Func<int> Total() { var net = 36; return () => net; } }")]
    [InlineData("public class Invoice { public int Total(bool paid) { var net = 36; if (paid) { System.Console.WriteLine(); return net; } return 0; } }")]
    [InlineData("public class Invoice { public int Total() { var net = 36; try { return net; } finally { } } }")]
    [InlineData("public class Invoice { public int Total(int[] all) { var net = 36; foreach (var part in all) return net; return 0; } }")]
    [InlineData("public class Invoice { public int Total() { var net = 36; System.Console.WriteLine(); return net; } }")]
    [InlineData("public class Invoice { public int Total() { var given = 36; Set(ref given); return 0; } private static void Set(ref int net) { } }")]
    [InlineData("public class Invoice { public async System.Threading.Tasks.Task<int> Total(System.Threading.Tasks.Task<int> net) { var counted = await net; return counted + await net; } }")]
    [InlineData("public class Invoice { public async System.Threading.Tasks.Task<int> Total(System.Threading.Tasks.Task<int> net) { var counted = await net; var tax = await net; return counted * tax + tax; } }")]
    [InlineData("public class Invoice { public int Total(object gate) { var net = 36; lock (gate) return net; } }")]
    [InlineData("public class Invoice { public object Total() { object net = 36; return Shown(net); } private static object Shown<T>(T value) => value!; }")]
    [InlineData("public class Invoice { public System.Func<int> Total() { System.Func<int> net = () => 36; return net; } }")]
    public void Rule_PassesALocalThatCannotBeWrittenWhereItIsRead(string snippet) =>
        Assert.Empty(
            new ReportedIds(new SingleUseLocalRule(), snippet)
        );

    [Theory]
    [InlineData("public class Invoice { public string Total() { var net = 36; return nameof(net); } }")]
    [InlineData("public class Invoice { public int Total(int[] parts) { ref var first = ref parts[0]; return first; } }")]
    [InlineData("public class Invoice { public int Total() { var net = () => 36; return net(); } }")]
    [InlineData("public class Invoice { public object Total() { var rate = (int total) => total; return rate; } }")]
    [InlineData("public class Invoice { public string Total() { var net = string.Concat(\"net\", 1); return $\"{net}\"; } }")]
    [InlineData("public class Invoice { public int Total(string text) { var valid = int.TryParse(text, out var net); return valid ? net : 0; } }")]
    [InlineData("public class Invoice { public int Total(int kind) { switch (kind) { case 1: var net = Sum(1); return Sum(net); default: net = 2; return net; } } private static int Sum(params int[] parts) => parts.Length; }")]
    public void Rule_PassesALocalWhosePlaceNeedsAVariable(string snippet) =>
        Assert.Empty(
            new ReportedIds(new SingleUseLocalRule(), snippet)
        );

    [Theory]
    [InlineData("public class Invoice { public (int, System.TimeSpan) Total() { var watch = System.Diagnostics.Stopwatch.StartNew(); var net = Sum(1); return (net + net, watch.Elapsed); } private static int Sum(params int[] parts) => parts.Length; }")]
    [InlineData("public class Invoice { public int Total(System.Collections.Generic.Stack<int> parts) { var count = parts.Count; return parts.Pop() + count; } }")]
    [InlineData("public class Invoice { public async System.Threading.Tasks.Task<int> Total() { var net = Read(); return await Read() + await net; } private static System.Threading.Tasks.Task<int> Read() => System.Threading.Tasks.Task.FromResult(1); }")]
    [InlineData("public class Invoice { public int Total(System.Collections.Generic.Stack<int> parts) { var last = parts.Pop(); if (parts.Count > 0) return last; return 0; } }")]
    [InlineData("public class Invoice { public int Total(System.Collections.Generic.Stack<int> parts) { var last = parts.Pop(); return parts.Count switch { 0 => last, _ => 0 }; } }")]
    [InlineData("public class Invoice { public int Total(System.Collections.Generic.Stack<int> parts) { var last = parts.Pop(); if (parts.Count > 0) return 0; else return last; } }")]
    [InlineData("public class Invoice { public int Total(System.Collections.Generic.Stack<int> parts) { var last = parts.Pop(); return parts.Count > 0 ? last : 0; } }")]
    [InlineData("public class Invoice { public bool Total(System.Collections.Generic.HashSet<int> parts, bool paid) { var removed = parts.Remove(1); return paid && removed; } }")]
    [InlineData("public class Invoice { public int Total(int net) { var old = net; return net++ + old; } }")]
    [InlineData("public class Invoice { private int total; public async System.Threading.Tasks.Task Add(System.Threading.Tasks.Task<int> net) { var counted = await net; total += counted; } }")]
    [InlineData("public struct Counter { private int count; public int Next() => ++count; } public class Invoice { private Counter counter; public int Total() { var copy = counter; return copy.Next(); } }")]
    [InlineData("public class Invoice { public (int, int) Total(int net) { var old = net; return (Taxed(ref net), old); } private static int Taxed(ref int net) => ++net; }")]
    [InlineData("public class Invoice { public (bool, int) Total(string text, int net) { var old = net; return (int.TryParse(text, out net), old); } }")]
    [InlineData("public class Invoice { public (Page, int) Total(int net) { var old = net; return (new Page(ref net), old); } } public class Page { public Page(ref int number) => ++number; }")]
    [InlineData("public class Invoice { public (bool, System.IO.Stream) Total(string path) { var stream = new System.IO.FileStream(path, System.IO.FileMode.Create); return (System.IO.File.Exists(path), stream); } }")]
    [InlineData("public class Invoice { public (bool, System.IO.FileStream) Total(string path) { System.IO.FileStream stream = new(path, System.IO.FileMode.Create); return (System.IO.File.Exists(path), stream); } }")]
    public void Rule_PassesALocalWhoseValueWouldChangeElsewhere(string snippet) =>
        Assert.Empty(
            new ReportedIds(new SingleUseLocalRule(), snippet)
        );

    [Fact]
    public void Rule_PassesALocalThatAnotherBuildReadsToo() =>
        Assert.Empty(
            new ReportedIds(
                new SingleUseLocalRule(),
                """
                public class Invoice
                {
                    public int Total()
                    {
                        var net = 36;
                #if DRAFT
                        System.Console.WriteLine(net);
                #endif
                        return net;
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_NamesTheLocal() =>
        Assert.Equal(
            "'net' is read once. Write its value where it is read.",
            new ReportedDiagnostics(
                new SingleUseLocalRule(),
                "public class Invoice { public int Total() { var net = 36; return net; } }"
            ).Single()
                .GetMessage()
        );

    [Fact]
    public void Rule_WarnsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Warning,
            new SingleUseLocalRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
