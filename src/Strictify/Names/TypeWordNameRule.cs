using System;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Names;

/// <summary>A rule that reports a name that holds the word type, the media type of raw data let pass.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TypeWordNameRule() : NameRuleEnvelope(
    "STRICT4004",
    "A name leaves the word type out",
    "'{0}' speaks of a type. Name the thing itself: what an 'IInvoice[] types' holds are 'invoices'.",
    DiagnosticSeverity.Error,
    symbol => Regex.IsMatch(symbol.Name, TYPE_WORD)
        ? new[] { new object[] { symbol.Name } }
        : Array.Empty<object[]>()
)
{
    private const string TYPE_WORD =
        "(?<![Mm]edia|[Cc]ontent|[Mm]ime|MIME|MEDIA_|CONTENT_|MIME_)(?:(?<![A-Za-z])types?|Types?|(?<![A-Z])TYPES?)(?![a-z]|Script)";
}
