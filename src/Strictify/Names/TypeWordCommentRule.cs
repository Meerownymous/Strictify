using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Names;

/// <summary>A rule that reports a doc comment that speaks of a type, the media type of raw data let pass.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TypeWordCommentRule() : CommentRuleEnvelope(
    "STRICT4003",
    "A doc comment speaks of the thing itself",
    "The doc comment says '{0}'. Name the thing itself: \"The store of one entity\" in place of \"The store of entities of type T\".",
    (comment, _, _) =>
        Regex.Matches(comment.AsProse(), TYPE_WORD, RegexOptions.IgnoreCase)
            .Cast<Match>()
            .Take(1)
            .Select(word => new object[] { word.Value })
)
{
    private const string TYPE_WORD = @"(?<!\b(?:media|content|MIME)[ -])\btypes?\b";
}
