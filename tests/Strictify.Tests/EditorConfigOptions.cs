using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Tests;

// The compiler asks for a base class in place of an interface.
#pragma warning disable STRICT1003
/// <summary>The options that an .editorconfig with these lines gives to every C# file, as the compiler reads them.</summary>
public sealed class EditorConfigOptions(string lines) : AnalyzerConfigOptionsProvider
#pragma warning restore STRICT1003
{
    /// <summary>The lines that name a property of the build, which the compiler hands over for the whole project.</summary>
    public override AnalyzerConfigOptions GlobalOptions =>
        new ConfigOptions(Configs().GlobalConfigOptions.AnalyzerOptions);

    public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) =>
        new ConfigOptions(
            Configs()
                .GetOptionsForSourcePath($"/{tree.FilePath}")
                .AnalyzerOptions
        );

    public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => GlobalOptions;

    private AnalyzerConfigSet Configs() =>
        AnalyzerConfigSet.Create(
            new[]
            {
                AnalyzerConfig.Parse($"[*.cs]\n{lines}", "/.editorconfig"),
                AnalyzerConfig.Parse($"is_global = true\n{BuildProperties()}", "/.globalconfig")
            }
        );

    private string BuildProperties() =>
        string.Join(
            '\n',
            lines.Split('\n')
                .Where(line => line.StartsWith("build_property."))
        );
}
