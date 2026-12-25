# STRICT4008: A doc comment is one short sentence

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want a reader to take in an object at a glance. One sentence makes its author say what the object is. The mechanism
then stays in the code, where it can change without the comment.

```csharp
// Breaks the rule
/// <summary>An HTTP client. It wraps the given client and sends
/// the given request again.</summary>
public sealed class RetryingClient : IClient { }

// Follows it
/// <summary>An HTTP client that sends a failed request again.
/// </summary>
public sealed class RetryingClient : IClient { }
```

The rule reads the `<summary>` and the `<remarks>`, each by itself. It reports five things:

- several sentences
- more than 25 words, where a piece of code or a reference counts as one
- "the given" more than once
- a semicolon, which hides a second sentence
- "where" for a condition, right behind "none", "null", "nothing", "empty", "true" or "false"

```csharp
// Breaks the rule
/// <summary>Counts an order; the first one opens the cart.
/// </summary>
public delegate int Counted(string order);

/// <summary>The order, or None where there is none.</summary>
public delegate string Found(int number);

// Follows it
/// <summary>The order, or None if there is none.</summary>
public delegate string Found(int number);
```

Behind any other word, "where" may name a place, so the rule leaves it alone. It also leaves out what stands in `<c>`,
`<code>` or `<see>`.

It works in a project without a documentation file too.

## Your own exceptions

A central interface may have more to say than one sentence. We list it in the `.editorconfig`, and its remarks are then
free:

```ini
[*.cs]
strictify.interfaces_with_remarks = IOrders, IPosts
```

Its summary stays one sentence, and so do the comments of its members.
