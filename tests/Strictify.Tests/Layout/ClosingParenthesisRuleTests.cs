using Microsoft.CodeAnalysis;
using Strictify.Layout;
using Xunit;

namespace Strictify.Tests.Layout;

public sealed class ClosingParenthesisRuleTests
{
    [Fact]
    public void Rule_ReportsAParenthesisBehindTheLastArgument() =>
        Assert.Equal(
            ["STRICT2001"],
            new ReportedIds(
                new ClosingParenthesisRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Most() => Math.Max(
                        1,
                        2);
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsAParenthesisDeeperThanItsOpeningLine() =>
        Assert.Equal(
            ["STRICT2001"],
            new ReportedIds(
                new ClosingParenthesisRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Most() => Math.Max(
                        1,
                        2
                        );
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsAParenthesisBehindTheLastParameter() =>
        Assert.Equal(
            ["STRICT2001"],
            new ReportedIds(
                new ClosingParenthesisRule(),
                """
                public record Post(
                    int Likes,
                    int Shares);
                """
            )
        );

    [Fact]
    public void Rule_ReportsAParenthesisBehindABrokenCondition() =>
        Assert.Equal(
            ["STRICT2001"],
            new ReportedIds(
                new ClosingParenthesisRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        if (likes.Length > 0 &&
                            likes[0] > 0)
                            return 1;
                        return 0;
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsAParenthesisBehindAnArgumentOnALevelLine() =>
        Assert.Equal(
            ["STRICT2001"],
            new ReportedIds(
                new ClosingParenthesisRule(),
                """
                public record Post(
                int Likes, int Shares);
                """
            )
        );

    [Fact]
    public void Rule_ReportsAParenthesisDeeperThanTheLastLineOfARawString() =>
        Assert.Equal(
            ["STRICT2001"],
            new ReportedIds(
                new ClosingParenthesisRule(),
                """"
                public class Post
                {
                    public string Text() =>
                        """
                        draft
                        """.Replace(
                            "draft",
                            "paid"
                            );
                }
                """"
            )
        );

    [Fact]
    public void Rule_PassesAParenthesisLevelWithItsOpeningLine() =>
        Assert.Empty(
            new ReportedIds(
                new ClosingParenthesisRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Most() => Math.Max(
                        1,
                        2
                    );
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAParenthesisBehindTheBraceOfALambdaBlock() =>
        Assert.Empty(
            new ReportedIds(
                new ClosingParenthesisRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public Task Saved() => Task.Run(() =>
                    {
                    });
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesTwoParenthesesClosingPairsOfOneLine() =>
        Assert.Empty(
            new ReportedIds(
                new ClosingParenthesisRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Most() => Math.Abs(Math.Max(
                        1,
                        2
                    ));
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAPairOnOneLine() =>
        Assert.Empty(
            new ReportedIds(
                new ClosingParenthesisRule(),
                """
                public record Post(int Likes, int Shares);
                """
            )
        );

    [Fact]
    public void Rule_PassesAnEmptyPairAndAMissingArgumentList() =>
        Assert.Empty(
            new ReportedIds(
                new ClosingParenthesisRule(),
                """
                public class Post() { public Post Draft() => new() { }; }
                """
            )
        );

    [Fact]
    public void Rule_PassesAParenthesisLevelWithTheLastLineOfARawString() =>
        Assert.Empty(
            new ReportedIds(
                new ClosingParenthesisRule(),
                """"
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public string Text() =>
                        """
                        draft
                        """.Replace(
                            "draft",
                            "paid"
                        );
                }
                """"
            )
        );

    [Fact]
    public void Rule_PassesAPairThatOpensBehindTheTextOfAString() =>
        Assert.Empty(
            new ReportedIds(
                new ClosingParenthesisRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public string Text() => @"
                      draft".Replace(
                        "draft",
                        "paid"
                    );
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesWindowsLineEndings() =>
        Assert.Empty(
            new ReportedIds(
                new ClosingParenthesisRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Most() => Math.Max(
                        1,
                        2
                    );
                }
                """.Replace("\n", "\r\n")
            )
        );

    [Fact]
    public void Rule_PassesTabs() =>
        Assert.Empty(
            new ReportedIds(
                new ClosingParenthesisRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Most() => Math.Max(
                        1,
                        2
                    );
                }
                """.Replace("    ", "\t")
            )
        );

    [Fact]
    public void Rule_ReportsAParenthesisBehindTheLastArgumentWithWindowsLineEndings() =>
        Assert.Equal(
            ["STRICT2001"],
            new ReportedIds(
                new ClosingParenthesisRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Most() => Math.Max(
                        1,
                        2);
                }
                """.Replace("\n", "\r\n")
            )
        );

    [Fact]
    public void Rule_NamesTheLineOfTheOpeningSign() =>
        Assert.Equal(
            "This ')' closes a pair opened on line 1. Begin a line with it, at the indentation of line 1.",
            new ReportedDiagnostics(
                new ClosingParenthesisRule(),
                """
                public record Post(
                    int Likes);
                """
            ).Single()
                .GetMessage()
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new ClosingParenthesisRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
