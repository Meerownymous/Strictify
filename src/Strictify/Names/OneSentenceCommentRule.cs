using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Names;

/// <summary>
/// A rule that reports a doc comment of more than one short sentence, or with a wording that is hard to read.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class OneSentenceCommentRule() : CommentRuleEnvelope(
    "STRICT4008",
    "A doc comment is one short sentence",
    "The doc comment {1} in its {0}. Say what the object is in one sentence of 25 words at most, with \"the given\" once at most.",
    (comment, documentedToken, options) =>
        Regex.Matches(comment, BLOCK, RegexOptions.Singleline)
            .Cast<Match>()
            .Where(block => block.Groups[1].Value == "summary" || !MayRemark(documentedToken, options))
            .SelectMany(block =>
                Faults(
                    block.Groups[2]
                        .Value
                        .AsProse()
                ).Take(1)
                    .Select(fault => new object[] { block.Groups[1].Value, fault })
            )
)
{
    private const int MAX_WORDS = 25;

    private const string BLOCK = @"<(summary|remarks)\b[^>]*>(.*?)</\1>";

    private const string ABBREVIATION = @"\b(?:\p{L}\.\p{L}|cf|vs|etc|approx|ca|Dr|Mr|Mrs|Ms|Prof|St)";

    // The space tells a semicolon of the sentence from one in quotation marks.
    private const string JOINING_SEMICOLON = @"; (?![""'”’])";

    // Elsewhere "where" may name a place. Behind an answer, such as "or none", it states a condition.
    private const string CONDITIONAL_WHERE =
        @"(?:^|[,:;.] |\b(?:or|and) )(none|null|nothing|empty|true|false) where\b";

    /// <summary>Whether the comment is that of an interface whose remarks may be longer.</summary>
    private static bool MayRemark(SyntaxToken documentedToken, AnalyzerOptions options) =>
        documentedToken.Parent is { } node
        && node.AncestorsAndSelf()
            .OfType<InterfaceDeclarationSyntax>()
            .Any(contract =>
                contract.GetFirstToken() == documentedToken
                && new ListedNames(options, contract.GetLocation(), "strictify.interfaces_with_remarks")
                    .Contains(contract.Identifier.ValueText)
            );

    private static IEnumerable<string> Faults(string prose)
    {
        if (Regex.IsMatch(prose, $@"(?<!{ABBREVIATION})[.!?] +\p{{Lu}}"))
            yield return "has several sentences";
        var count = Regex.Matches(prose, @"\w[\w'’-]*").Count;
        if (count > MAX_WORDS)
            yield return $"has {count} words";
        if (Regex.Matches(prose, @"\bthe given\b", RegexOptions.IgnoreCase).Count > 1)
            yield return "says \"the given\" more than once";
        if (Regex.IsMatch(prose, JOINING_SEMICOLON))
            yield return "joins two sentences with a semicolon";
        if (Regex.IsMatch(prose, CONDITIONAL_WHERE, RegexOptions.IgnoreCase))
            yield return "says \"where\" for \"if\"";
    }
}
