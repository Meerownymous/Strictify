using Microsoft.CodeAnalysis;
using Strictify.Flow;
using Xunit;

namespace Strictify.Tests.Flow;

public sealed class SingleReturnRuleTests
{
    [Theory]
    [InlineData("public class Discount { public int Of(int total) { if (total < 0) return 0; return total / 10; } }")]
    [InlineData("public class Discount { public void Show(int total) { if (total < 0) return; if (total > 9) return; } }")]
    [InlineData("public class Discount { public System.Func<int, int> Of() => total => { if (total < 0) return 0; return 1; }; }")]
    [InlineData("public class Discount { public System.Func<int, int> Of() => delegate(int total) { if (total < 0) return 0; return 1; }; }")]
    [InlineData("public class Discount { public int Rate { get { if (System.Environment.Is64BitProcess) return 0; return 1; } } }")]
    [InlineData("public class Discount { public int Of(int total) { return Rate(); int Rate() { if (total < 0) return 0; return 1; } } }")]
    [InlineData("public class Discount { public int Of(string total) { try { return int.Parse(total); } catch { return 0; } } }")]
    [InlineData("public class Discount { public int Of(int total) { switch (total) { case 0: return 0; default: return 1; } } }")]
    public void Rule_ReportsASecondReturn(string snippet) =>
        Assert.Equal(
            ["STRICT3001"],
            new ReportedIds(new SingleReturnRule(), snippet)
        );

    [Fact]
    public void Rule_ReportsEachReturnBeyondTheFirst() =>
        Assert.Equal(
            ["STRICT3001", "STRICT3001"],
            new ReportedIds(
                new SingleReturnRule(),
                "public class Discount { public int Of(int total) { if (total < 0) return 0; if (total > 9) return 9; return 1; } }"
            )
        );

    [Theory]
    [InlineData("public class Discount { public int Of(int total) { var rate = total; return rate < 0 ? 0 : rate * rate; } }")]
    [InlineData("public class Discount { public int Of() { System.Func<int> rate = () => { return 1; }; return rate(); } }")]
    [InlineData("public class Discount { public int Of() { return Rate(); int Rate() { return 1; } } }")]
    [InlineData("public class Discounts { public System.Collections.Generic.IEnumerable<int> All() { yield return 1; yield return 2; } }")]
    [InlineData("public class Discounts { public System.Collections.Generic.IEnumerable<int> All(bool none) { if (none) yield break; yield return 2; } }")]
    [InlineData("public class Discount { public void Show(int total) { if (total < 0) return; System.Console.Write(total); } }")]
    [InlineData("public class Discount { public int Rate { get { return 1; } set { return; } } }")]
    public void Rule_PassesOneReturnInEachFunction(string snippet) =>
        Assert.Empty(
            new ReportedIds(new SingleReturnRule(), snippet)
        );

    [Theory]
    [InlineData("if (args.Length > 0) return 1; return 0;", "STRICT3001")]
    [InlineData("return Rate(); int Rate() { return 0; }", "")]
    public void Rule_CountsTheStatementsAtTheTopOfAFile(string snippet, string id) =>
        Assert.Equal(
            id,
            string.Join(
                "",
                new ReportedIds(new SingleReturnRule(), snippet)
                    .Where(reported => reported.StartsWith("STRICT"))
            )
        );

    [Theory]
    [InlineData("public class Discount { public int Of(int total) { if (total < 0) return 0; return 1; } }", "Choose the value in one expression")]
    [InlineData("public class Discount { public void Show(int total) { if (total < 0) return; return; } }", "Put the rest of the work under a condition.")]
    public void Rule_SaysWhatToDoInstead(string snippet, string advice) =>
        Assert.StartsWith(
            $"This is a further return. {advice}",
            new ReportedDiagnostics(new SingleReturnRule(), snippet)
                .Single()
                .GetMessage()
        );

    [Fact]
    public void Rule_WarnsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Warning,
            new SingleReturnRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
