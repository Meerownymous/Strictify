# STRICT1023: No ?? stands in for a missing value

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to see where a value may be missing. A `??` puts a stand-in where a null came, and nobody learns that something
was missing. The rule reports `??` and `??=`.

A `OneOf` names the missing case where the value comes from, and the caller chooses what it means:

```csharp
// Breaks the rule
public string Title(Post? post) =>
    post?.Title ?? "Untitled";

// Follows it
public string Title(OneOf<Post, NoPost> answer) =>
    answer.Match(post => post.Title, _ => "Untitled");
```

Where a library hands you a null, one statement replaces it. [STRICT1016](STRICT1016.md) shows how to mark it. That
statement compares with `null` and needs no `??`.
