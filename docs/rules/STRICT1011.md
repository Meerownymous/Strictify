# STRICT1011: A record holds values

| Tolerant | Harsh |
| --- | --- |
| warning | error |

Two records are equal if their values are equal. An object behind an interface breaks this, for it is equal only to
itself. It cannot be written to a file as a value either.

```csharp
// Breaks the rule
public sealed record Draft(string Title, IAuthor Author);

// Follows it: the record keeps what the author answers
public sealed record Draft(string Title, string AuthorName);
```

A record that needs the object itself is a class. The rule also finds the interface inside an array, a collection or a
tuple: `IReadOnlyList<IAuthor>`.

## What passes

- The interfaces of .NET and of packages, such as `IReadOnlyList<Guid>`
- A class that holds an interface
- A static member of a record

The interfaces of every project that yours references count as your own code.
