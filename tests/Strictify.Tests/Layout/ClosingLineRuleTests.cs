using Microsoft.CodeAnalysis;
using Strictify.Layout;
using Xunit;

namespace Strictify.Tests.Layout;

public sealed class ClosingLineRuleTests
{
    [Fact]
    public void Rule_ReportsACallBelowAClosingParenthesis() =>
        Assert.Equal(
            ["STRICT2006"],
            new ReportedIds(
                new ClosingLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes.Where(
                            like => like > 0
                        )
                            .Count();
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsACallBelowSeveralClosingSigns() =>
        Assert.Equal(
            ["STRICT2006"],
            new ReportedIds(
                new ClosingLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes.Concat(
                            new[]
                            {
                                1
                            })
                            .Count();
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsAMemberBelowAClosingBrace() =>
        Assert.Equal(
            ["STRICT2006"],
            new ReportedIds(
                new ClosingLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return new System.Text.StringBuilder
                        {
                            Capacity = 1
                        }
                            .Length;
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsAConditionalAccessBelowAClosingParenthesis() =>
        Assert.Equal(
            ["STRICT2006"],
            new ReportedIds(
                new ClosingLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public string? Text(object post) =>
                        Convert.ToString(
                            post
                        )
                            ?.Trim();
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesACallBehindAClosingParenthesis() =>
        Assert.Empty(
            new ReportedIds(
                new ClosingLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes.Where(
                            like => like > 0
                        ).Count();
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesACallBelowALineThatHoldsMore() =>
        Assert.Empty(
            new ReportedIds(
                new ClosingLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes.Where(like => like > 0)
                            .Count();
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesACallBelowAClosingLineAndAComment() =>
        Assert.Empty(
            new ReportedIds(
                new ClosingLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes.Where(
                            like => like > 0
                        )
                            // the positive ones are counted
                            .Count();
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesACallBelowADirective() =>
        Assert.Empty(
            new ReportedIds(
                new ClosingLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes.Where(
                            like => like > 0
                        )
                        #if !DRAFT
                            .Distinct()
                        #endif
                            .Count();
                    }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesACallBelowTheLastLineOfARawString() =>
        Assert.Empty(
            new ReportedIds(
                new ClosingLineRule(),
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
                            """
                            .Length;
                    }
                }
                """"
            )
        );

    [Fact]
    public void Rule_PassesACallBehindAClosingParenthesisWithWindowsLineEndings() =>
        Assert.Empty(
            new ReportedIds(
                new ClosingLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes.Where(
                            like => like > 0
                        ).Count();
                    }
                }
                """.Replace("\n", "\r\n")
            )
        );

    [Fact]
    public void Rule_ReportsACallBelowAClosingParenthesisWithWindowsLineEndings() =>
        Assert.Equal(
            ["STRICT2006"],
            new ReportedIds(
                new ClosingLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    private int[] Given() => [1, 2];

                    public int Count(int[] likes)
                    {
                        return likes.Where(
                            like => like > 0
                        )
                            .Count();
                    }
                }
                """.Replace("\n", "\r\n")
            )
        );

    [Fact]
    public void Rule_WarnsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Warning,
            new ClosingLineRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
