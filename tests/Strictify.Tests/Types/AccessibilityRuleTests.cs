using Microsoft.CodeAnalysis.CSharp;
using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class AccessibilityRuleTests
{
    [Theory]
    [InlineData("internal sealed class Order { }")]
    [InlineData("sealed class Order { }")]
    [InlineData("internal interface IOrder { }")]
    [InlineData("internal enum Payment { Open, Paid }")]
    [InlineData("file sealed class Order { }")]
    [InlineData("public abstract class Order { protected abstract string Number(); }")]
    [InlineData("public sealed class Order { internal string Number() => \"7\"; }")]
    [InlineData("public abstract class Order { public string Number { get; protected set; } = \"7\"; }")]
    [InlineData("public abstract class Order { public string Number { internal get; set; } = \"7\"; }")]
    [InlineData("public abstract class Order { protected Order() { } }")]
    [InlineData("public abstract class Order { protected readonly int total = 1; }")]
    [InlineData("public abstract class Order { protected internal event System.Action Paid { add { } remove { } } }")]
    public void Rule_ReportsWhatIsNeitherPublicNorPrivate(string snippet) =>
        Assert.Equal(
            ["STRICT1007"],
            new ReportedIds(new AccessibilityRule(), snippet)
        );

    [Theory]
    [InlineData("internal sealed class Order { }", "'Order' is internal.")]
    [InlineData("file sealed class Order { }", "'Order' is file.")]
    [InlineData("public class Order { protected int total = 1; }", "'total' is protected.")]
    [InlineData("public class Order { protected internal int total = 1; }", "'total' is protected internal.")]
    [InlineData("public class Order { private protected int total = 1; }", "'total' is private protected.")]
    public void Rule_NamesTheKeyword(string snippet, string message) =>
        Assert.StartsWith(
            message,
            new ReportedDiagnostics(new AccessibilityRule(), snippet)
                .Single()
                .GetMessage()
        );

    [Theory]
    [InlineData("public abstract class Order(string number) { public string Number() => number; }")]
    [InlineData("public abstract record Order(string Number);")]
    public void Rule_PassesThePrimaryConstructorOfAnAbstractClass(string snippet) =>
        Assert.Empty(
            new ReportedIds(new AccessibilityRule(), snippet)
        );

    [Fact]
    public void Rule_PassesPublicAndPrivate() =>
        Assert.Empty(
            new ReportedIds(
                new AccessibilityRule(),
                """
                public interface IOrder { string Number(); }
                public sealed class Order : IOrder
                {
                    private readonly string digits = "7";
                    static Order() { }
                    public string Number() => Padded();
                    string IOrder.Number() => Number();
                    private string Padded() => digits.PadLeft(4);
                    private sealed class Line { }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesARedeclaredProtectedMember() =>
        Assert.Empty(
            new ReportedIds(
                new AccessibilityRule(),
                """
                public sealed class PaymentDeclinedException : System.Exception
                {
                    public override string Message => "declined";
                }
                public sealed class ByTotal : System.Collections.Generic.Comparer<int>
                {
                    public override int Compare(int x, int y) => x - y;
                }
                public sealed class Wait : System.Threading.WaitHandle
                {
                    protected override void Dispose(bool explicitDisposing) { }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAFinalizer() =>
        Assert.Empty(
            new ReportedIds(new AccessibilityRule(), "public sealed class OrderFile { ~OrderFile() { } }")
        );

    [Fact]
    public void Rule_PassesTheClassOfTopLevelStatements() =>
        Assert.DoesNotContain(
            "STRICT1007",
            new ReportedIds(new AccessibilityRule(), "System.Console.WriteLine(Total()); static int Total() => 7;")
        );

    [Fact]
    public void Rule_PassesWhatAGeneratedFileAddsToAClass() =>
        Assert.Empty(
            new ReportedIds(
                new AccessibilityRule(),
                [
                    CSharpSyntaxTree.ParseText("public partial class Order { }", path: "Order.cs"),
                    CSharpSyntaxTree.ParseText("public partial class Order { internal int total = 1; }", path: "Order.g.cs")
                ]
            )
        );
}
