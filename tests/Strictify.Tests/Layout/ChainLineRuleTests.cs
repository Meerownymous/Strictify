using Microsoft.CodeAnalysis;
using Strictify.Layout;
using Xunit;

namespace Strictify.Tests.Layout;

public sealed class ChainLineRuleTests
{
    [Fact]
    public void Rule_ReportsACallBehindAnotherOneInABrokenChain() =>
        Assert.Equal(
            ["STRICT2002"],
            new ReportedIds(
                new ChainLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes.Where(like => like > 0).Distinct()
                            .Count();
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsACallBehindTheOneTheChainStartsWith() =>
        Assert.Equal(
            ["STRICT2002"],
            new ReportedIds(
                new ChainLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return Given().Distinct()
                            .Count();
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsACallBesideTheConstructionABrokenChainStartsWith() =>
        Assert.Equal(
            ["STRICT2002"],
            new ReportedIds(
                new ChainLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return new System.Collections.Generic.List<int>(likes).Distinct()
                            .Count();
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsADotDeeperThanOneLevel() =>
        Assert.Equal(
            ["STRICT2002"],
            new ReportedIds(
                new ChainLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes.Distinct()
                                .Count();
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsADotLevelWithItsStart() =>
        Assert.Equal(
            ["STRICT2002"],
            new ReportedIds(
                new ChainLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes.Distinct()
                        .Count();
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsAConditionalAccessDeeperThanOneLevel() =>
        Assert.Equal(
            ["STRICT2002"],
            new ReportedIds(
                new ChainLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public string Author(string[]? authors) =>
                        $"{Trimmed(authors)}";

                    private static string? Trimmed(string[]? authors) =>
                        authors
                                ?.First()
                            .Trim();
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAFirstCallOnTheLineOfItsReceiver() =>
        Assert.Empty(
            new ReportedIds(
                new ChainLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes.Distinct()
                            .Count();
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAFirstCallOnALineOfItsOwn() =>
        Assert.Empty(
            new ReportedIds(
                new ChainLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes
                            .Distinct()
                            .Count();
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAFirstCallBehindAConditionalAccess() =>
        Assert.Empty(
            new ReportedIds(
                new ChainLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public string? Author(string[]? authors) =>
                        authors?.First()
                            .Trim();
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesConditionalAccessesOneLevelUnderTheirStart() =>
        Assert.Empty(
            new ReportedIds(
                new ChainLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public string? Author(string[]? authors) =>
                        authors
                            ?.First()
                            ?.Trim()
                            .ToUpper();
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAChainOnOneLine() =>
        Assert.Empty(
            new ReportedIds(
                new ChainLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes.Where(like => like > 0).Distinct().Count();
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAConstructionAloneOnTheFirstLine() =>
        Assert.Empty(
            new ReportedIds(
                new ChainLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return new System.Collections.Generic.List<int>(likes)
                            .Distinct()
                            .Count();
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesACallBehindAClosingLine() =>
        Assert.Empty(
            new ReportedIds(
                new ChainLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes
                            .Where(
                                like => like > 0
                            ).Distinct()
                            .Count();
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesACallBetweenComments() =>
        Assert.Empty(
            new ReportedIds(
                new ChainLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes
                            // a like counts once
                            .Distinct()
                            /* for each author */ .Count();
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAFirstCallBesideASpelledOutValue() =>
        Assert.Empty(
            new ReportedIds(
                new ChainLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return "draft,paid".Split(',')
                            .Count();
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesCallsUnderARawString() =>
        Assert.Empty(
            new ReportedIds(
                new ChainLineRule(),
                """"
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return """
                            draft
                            paid
                            """.Split('\n')
                                .Count();
                    }
                }
                """"
            )
        );

    [Fact]
    public void Rule_PassesCallsUnderTheLineARawStringBeginsOn() =>
        Assert.Empty(
            new ReportedIds(
                new ChainLineRule(),
                """"
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return """
                            draft
                            paid
                            """.Split('\n')
                            .Count();
                    }
                }
                """"
            )
        );

    [Fact]
    public void Rule_PassesAChainThatBeginsBehindTheTextOfAString() =>
        Assert.Empty(
            new ReportedIds(
                new ChainLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return string.Concat(@"
                         draft", likes.Distinct()
                            .Count()
                        ).Length;
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesWindowsLineEndings() =>
        Assert.Empty(
            new ReportedIds(
                new ChainLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes
                            .Distinct()
                            .Count();
                    }
                }
                """.Replace("\n", "\r\n")
            )
        );

    [Fact]
    public void Rule_PassesTabs() =>
        Assert.Empty(
            new ReportedIds(
                new ChainLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes
                            .Distinct()
                            .Count();
                    }
                }
                """.Replace("    ", "\t")
            )
        );

    [Fact]
    public void Rule_ReportsADotTwoTabsDeep() =>
        Assert.Equal(
            ["STRICT2002"],
            new ReportedIds(
                new ChainLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes
                                .Count();
                    }
                }
                """.Replace("    ", "\t")
            )
        );

    [Fact]
    public void Rule_PassesTheIndentSizeOfTheEditorConfig() =>
        Assert.Empty(
            new ReportedIds(
                new ChainLineRule(),
                """
                using System.Linq;
                public class Likes
                {
                  public int Count(int[] likes) =>
                    likes.Distinct()
                      .Count();
                }
                """,
                "indent_size = 2"
            )
        );

    [Fact]
    public void Rule_ReportsADotDeeperThanTheIndentSizeOfTheEditorConfig() =>
        Assert.Equal(
            ["STRICT2002"],
            new ReportedIds(
                new ChainLineRule(),
                """
                using System.Linq;
                public class Likes
                {
                  public int Count(int[] likes) =>
                    likes.Distinct()
                        .Count();
                }
                """,
                "indent_size = 2"
            )
        );

    [Fact]
    public void Rule_PassesTheTabWidthOfTheEditorConfig() =>
        Assert.Empty(
            new ReportedIds(
                new ChainLineRule(),
                """
                using System.Linq;
                public class Likes
                {
                  public int Count(int[] likes) =>
                    likes.Distinct()
                      .Count();
                }
                """,
                "indent_size = tab\ntab_width = 2"
            )
        );

    [Fact]
    public void Rule_NamesTheSignAndTheLineOfTheStart() =>
        Assert.Equal(
            "This '.' belongs to the chain starting on line 4. Begin a line with it, one level under line 4.",
            new ReportedDiagnostics(
                new ChainLineRule(),
                """
                using System.Linq;
                public class Likes
                {
                    public int Count(int[] likes) => likes
                            .Count();
                }
                """
            ).Single()
                .GetMessage()
        );

    [Fact]
    public void Rule_WarnsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Warning,
            new ChainLineRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
