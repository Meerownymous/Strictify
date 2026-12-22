using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Strictify.Names;

/// <summary>The words of a name, where a run of capitals is one word and digits belong to the word before them.</summary>
public sealed class NameWords(string name) : IEnumerable<string>
{
    // SQLServer is SQL and Server, Utf8Json is Utf8 and Json.
    private const string WORD = @"\p{Lu}+(?!\p{Ll})\d*|\p{Lu}?\p{Ll}+\d*|\d+";

    public IEnumerator<string> GetEnumerator() =>
        Regex.Matches(name, WORD)
            .Cast<Match>()
            .Select(word => word.Value)
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
