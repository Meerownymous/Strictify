# STRICT1008: An object carries data or behaviour

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

An empty class says something by its name alone. A caller that is told `Paid` still has to ask which invoice was paid.
We want the answer to bring that along.

```csharp
// Breaks the rule
public sealed record Paid;

// Follows it
public sealed record Paid(Guid InvoiceId);
```

The rule reports a class, a struct or a record without a field, a property, an event or a method. A constructor alone
counts as empty.

## strictify.empty_types lists what may be empty

Some code asks for an empty class now and then, such as a query that takes a filter and has nothing to filter by. We
list the names of such classes in the `.editorconfig`:

```ini
[*.cs]
strictify.empty_types = Filter, Nothing
```

The option takes simple names, separated by commas. Without it no name is listed.

## What passes

- A class with a base class, such as an exception, for it inherits what the base class carries
- A class whose interface comes from a package, as `ICollectionFixture<T>` of xunit does
- A `partial` class that a source generator fills
- A class that only nests test classes of xunit
