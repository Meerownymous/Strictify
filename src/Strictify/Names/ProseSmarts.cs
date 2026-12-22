namespace Strictify.Names;

/// <summary>The prose of a doc comment.</summary>
public static class ProseSmarts
{
    /// <summary>The words of a doc comment, where a piece of code and a reference count as one word each.</summary>
    public static string AsProse(this string comment) =>
        new AsProse(comment)
            .Value();
}
