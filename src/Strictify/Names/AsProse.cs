using System.Net;
using System.Text.RegularExpressions;

namespace Strictify.Names;

/// <summary>The words of a doc comment, where a piece of code and a reference count as one word each.</summary>
public sealed class AsProse(string comment) : IScalar<string>
{
    private const string LINE_BEGINNING = @"^[ \t]*(?:///|/\*\*|\*(?!/))";

    private const string CODE =
        @"<(c|code)\b[^>]*>.*?</\1>|<(?:see|seealso|paramref|typeparamref)\b[^>]*/>";

    private const string TAG = @"<!--.*?-->|<[^>]+>";

    public string Value() =>
        Regex.Replace(
            WebUtility.HtmlDecode(
                Without(
                    TAG,
                    Regex.Replace(
                        Without(LINE_BEGINNING, comment),
                        CODE,
                        " code ",
                        RegexOptions.Singleline
                    )
                )
            ),
            @"\s+",
            " "
        ).Trim();

    private static string Without(string pattern, string text) =>
        Regex.Replace(text, pattern, " ", RegexOptions.Singleline | RegexOptions.Multiline);
}
