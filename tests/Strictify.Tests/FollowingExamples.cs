using System.Collections;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Strictify.Tests;

/// <summary>Each block of C# on the page of a rule, less the part that breaks the rule.</summary>
public sealed class FollowingExamples(string page) : IEnumerable<SyntaxTree>
{
    private const string BLOCK = "```csharp\n(.*?)```";

    private const string BREACH = "^// Breaks.*?(?=^// Follows|\\z)";

    public IEnumerator<SyntaxTree> GetEnumerator() =>
        Regex.Matches(
            File.ReadAllText(page),
            BLOCK,
            RegexOptions.Singleline
        ).Select(block =>
            Regex.Replace(
                block.Groups[1].Value,
                BREACH,
                "",
                RegexOptions.Singleline | RegexOptions.Multiline
            )
        ).Select(example =>
            // A script holds a statement or a method without a class around it, as a page shows them.
            CSharpSyntaxTree.ParseText(
                $"using Xunit;\n{example}",
                new CSharpParseOptions(kind: SourceCodeKind.Script),
                Path.GetFileName(page)
            )
        ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
