# STRICT4003: A doc comment speaks of the thing itself

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want a doc comment to describe what a reader works with. A shop has invoices, and the word "type" describes the
compiler's view of them. The signature shows that view already.

```csharp
// Breaks the rule
/// <summary>The store holding entities of type T.</summary>
public interface IStore<T> { }

// Follows it
/// <summary>The store of one entity.</summary>
public interface IStore<T> { }
```

The rule reads the whole doc comment, its parameters included. It works in a project without a documentation file too.

## What passes

- The media type, content type or MIME type of a file, for that is its name in the world.
- Code within the comment: `<c>`, `<code>` and the target of a `<see>`.
- An ordinary comment behind `//`.

## Another word for the verb

The rule takes the verb "to type" for the noun. "What a customer enters" says the same and passes.
