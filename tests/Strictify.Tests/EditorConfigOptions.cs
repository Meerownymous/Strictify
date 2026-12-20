using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Tests;

/// <summary>The options that an .editorconfig with these lines gives to every C# file, as the compiler reads them.</summary>
public sealed class EditorConfigOptions(string lines) : AnalyzerConfigOptionsProvider
{
    public override AnalyzerConfigOptions GlobalOptions => new ConfigOptions(new Dictionary<string, string>());

    public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) =>
        new ConfigOptions(
            AnalyzerConfigSet.Create(
                new[]
                {
                    AnalyzerConfig.Parse($"[*.cs]\n{lines}", "/.editorconfig")
                }
            ).GetOptionsForSourcePath($"/{tree.FilePath}")
                .AnalyzerOptions
        );

    public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => GlobalOptions;
}
