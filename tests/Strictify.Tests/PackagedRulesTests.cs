using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Xunit;

namespace Strictify.Tests;

public sealed class PackagedRulesTests
{
    [Fact]
    public void Rules_HaveAPageEach() =>
        Assert.Equal(
            Directory.GetFiles(
                Path.Combine(AppContext.BaseDirectory, "Pages")
            ).Select(page => Path.GetFileNameWithoutExtension(page))
                .Order(),
            new PackagedRules()
                .SelectMany(rule => rule.SupportedDiagnostics)
                .Select(descriptor => descriptor.Id)
                .Order()
        );

    [Fact]
    public void Rules_LinkToTheirPage() =>
        Assert.DoesNotContain(
            new PackagedRules()
                .SelectMany(rule => rule.SupportedDiagnostics),
            descriptor => !descriptor.HelpLinkUri.EndsWith($"/docs/rules/{descriptor.Id}.md")
        );

    [Fact]
    public void Rules_PassTheExamplesThatFollowThem() =>
        Assert.Empty(
            Directory.GetFiles(
                Path.Combine(AppContext.BaseDirectory, "Pages")
            ).SelectMany(page => new FollowingExamples(page))
                .SelectMany(example =>
                    new ReportedDiagnostics(
                        new PackagedRules()
                            .ToImmutableArray(),
                        [example]
                    )
                ).Where(diagnostic => diagnostic.Id.StartsWith("STRICT"))
                // An example leaves out the interface of a class, its body and the doc comments.
                .Where(diagnostic =>
                    diagnostic.Id is not (
                        "STRICT1003" or "STRICT1006" or "STRICT1008" or "STRICT1010" or "STRICT1014" or "STRICT1015"
                    )
                ).Select(diagnostic => $"{diagnostic}")
        );
}
