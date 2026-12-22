# STRICT1024: No ! hides a null

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want the compiler to warn of every null that may come. The sign `!` behind a value silences that warning, and the
null then fails while the program runs.

```csharp
// Breaks the rule
public string Title(Post? post) =>
    post!.Title;

// Follows it
public string Title(OneOf<Post, NoPost> answer) =>
    answer.Match(post => post.Title, _ => "Untitled");
```

Where a library hands you a null, one statement replaces it. [STRICT1016](STRICT1016.md) shows how to mark it.

A `!` in front of a condition and a `!=` are other signs, and pass.
