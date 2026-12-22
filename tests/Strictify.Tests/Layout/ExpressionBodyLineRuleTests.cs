using Microsoft.CodeAnalysis;
using Strictify.Layout;
using Xunit;

namespace Strictify.Tests.Layout;

public sealed class ExpressionBodyLineRuleTests
{
    [Fact]
    public void Rule_ReportsAnArrowBeginningALine() =>
        Assert.Equal(
            ["STRICT2004"],
            new ReportedIds(
                new ExpressionBodyLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Count()
                        => 1;
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsAnAwaitBelowItsArrow() =>
        Assert.Equal(
            ["STRICT2004"],
            new ReportedIds(
                new ExpressionBodyLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public async Task<int> Count() =>
                        await Task.FromResult(1);
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsABrokenChainBeginningBehindTheArrow() =>
        Assert.Equal(
            ["STRICT2004"],
            new ReportedIds(
                new ExpressionBodyLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Count(int[] likes) => likes.Distinct()
                        .Count();
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsABrokenChainBeginningBehindTheAwait() =>
        Assert.Equal(
            ["STRICT2004"],
            new ReportedIds(
                new ExpressionBodyLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public async Task<int> Count(Task<int> likes) => await likes
                        .WaitAsync(TimeSpan.FromSeconds(1));
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsABrokenConditionalBeginningBehindTheArrow() =>
        Assert.Equal(
            ["STRICT2004"],
            new ReportedIds(
                new ExpressionBodyLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Count(bool draft) => draft
                        ? 0
                        : 1;
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAnExpressionBelowItsArrow() =>
        Assert.Empty(
            new ReportedIds(
                new ExpressionBodyLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Count(int[] likes) =>
                        likes.Distinct()
                            .Count();
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAnAwaitBesideItsArrow() =>
        Assert.Empty(
            new ReportedIds(
                new ExpressionBodyLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public async Task<int> Count() => await
                        Task.FromResult(1);
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesACallWhoseArgumentsSpanLines() =>
        Assert.Empty(
            new ReportedIds(
                new ExpressionBodyLineRule(),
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
    public void Rule_PassesAMemberOnOneLine() =>
        Assert.Empty(
            new ReportedIds(
                new ExpressionBodyLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Count() => 1;
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesArrowsBetweenDirectives() =>
        Assert.Empty(
            new ReportedIds(
                new ExpressionBodyLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Count()
                    #if DRAFT
                        => 0;
                    #else
                        => 1;
                    #endif
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAnAwaitBehindADirective() =>
        Assert.Empty(
            new ReportedIds(
                new ExpressionBodyLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public async Task<int> Count() =>
                    #if !DRAFT
                        await Task.FromResult(1);
                    #else
                        await Task.FromResult(0);
                    #endif
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesABodyBelowAComment() =>
        Assert.Empty(
            new ReportedIds(
                new ExpressionBodyLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Count(int[] likes) =>
                        // a like counts once
                        likes.Distinct()
                            .Count();
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesARawStringBehindTheArrow() =>
        Assert.Empty(
            new ReportedIds(
                new ExpressionBodyLineRule(),
                """"
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public string Text() => """
                        draft
                        """;
                }
                """"
            )
        );

    [Fact]
    public void Rule_PassesAnExpressionBelowItsArrowWithWindowsLineEndings() =>
        Assert.Empty(
            new ReportedIds(
                new ExpressionBodyLineRule(),
                """
                using System;
                using System.Linq;
                using System.Threading.Tasks;

                public class Likes
                {
                    public int Count(int[] likes) =>
                        likes.Distinct()
                            .Count();
                }
                """.Replace("\n", "\r\n")
            )
        );

    [Fact]
    public void Rule_WarnsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Warning,
            new ExpressionBodyLineRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
