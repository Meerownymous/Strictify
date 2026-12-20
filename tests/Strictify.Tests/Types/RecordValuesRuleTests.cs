using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class RecordValuesRuleTests
{
    [Theory]
    [InlineData("public sealed record Draft(IPosts Posts);")]
    [InlineData("public readonly record struct Draft(IPosts Posts);")]
    [InlineData("public sealed record Draft(System.Collections.Generic.IReadOnlyList<IPosts> Posts);")]
    [InlineData("public sealed record Draft(IPosts[] Posts);")]
    [InlineData("public sealed record Draft((int Number, IPosts Posts) Pair);")]
    [InlineData("public sealed record Draft { public IPosts Posts { get; init; } = default!; }")]
    [InlineData("public sealed record Draft { private readonly IPosts posts = default!; }")]
    public void Rule_ReportsAnInterfaceOfTheCode(string record) =>
        Assert.Equal(
            ["STRICT1011"],
            new ReportedIds(
                new RecordValuesRule(),
                $$"""
                public interface IPosts { void Save(); }
                {{record}}
                """
            )
        );

    [Theory]
    [InlineData("build_property.StrictifyProjects = Library", "STRICT1011")]
    [InlineData("", "")]
    public void Rule_TellsAProjectOfTheCodeFromAPackage(string editorConfig, string ids) =>
        Assert.Equal(
            ids,
            string.Join(
                '|',
                new ReportedIds(
                    new RecordValuesRule(),
                    [
                        CSharpSyntaxTree.ParseText("public sealed record Upload(IPicture Picture);")
                    ],
                    editorConfig,
                    CSharpCompilation.Create(
                        "Library",
                        [
                            CSharpSyntaxTree.ParseText("public interface IPicture { int Width(); }")
                        ],
                        new PlatformReferences(),
                        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                    ).ToMetadataReference()
                )
            )
        );

    [Fact]
    public void Rule_NamesTheInterfaceWithinTheValue() =>
        Assert.StartsWith(
            "'Draft.Posts' holds 'IPosts',",
            new ReportedDiagnostics(
                new RecordValuesRule(),
                """
                using System.Collections.Generic;
                public interface IPosts { void Save(); }
                public sealed record Draft(IReadOnlyDictionary<string, IPosts[]> Posts);
                """
            ).Single()
                .GetMessage()
        );

    [Fact]
    public void Rule_PassesTheReadOnlyCollectionsOfTheSystem() =>
        Assert.Empty(
            new ReportedIds(
                new RecordValuesRule(),
                """
                using System;
                using System.Collections.Generic;
                public sealed record Changes(IReadOnlyDictionary<Guid, string> Saved, IReadOnlySet<Guid> Removed);
                """
            )
        );

    [Fact]
    public void Rule_PassesAClassHoldingAnInterfaceOfTheCode() =>
        Assert.Empty(
            new ReportedIds(
                new RecordValuesRule(),
                """
                public interface IPosts { void Save(); }
                public sealed class CachedPosts(IPosts inner) : IPosts
                {
                    private readonly IPosts kept = inner;
                    public void Save() => kept.Save();
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesWhatARecordSharesOrKeepsOutside() =>
        Assert.Empty(
            new ReportedIds(
                new RecordValuesRule(),
                """
                public interface IPosts { void Save(); }
                public sealed record Draft(string Title) { public static IPosts Posts => default!; }
                """
            )
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new RecordValuesRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
