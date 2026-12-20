# STRICT1002: A class implements one interface

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to know the role of a class from one name. A class with two interfaces has two roles, and a reader has to find
out which one a caller means. The rule counts the interfaces of a struct, a record and each base class in the same project too.

```csharp
// Breaks the rule
public sealed class Report : IOrders, IPrintable { }

// Follows it: the second class prints what the first one holds
public sealed class FileOrders : IOrders { }
public sealed class PrintedOrders(IOrders orders) : IPrintable { }
```

## Contracts of .NET count for nothing

They are plumbing of the language and say nothing about a role:

- `IDisposable` and `IAsyncDisposable`
- `IEquatable<T>` and `IComparable<T>`
- `IEnumerable` beside `IEnumerable<T>` or an interface that brings it, such as `IReadOnlyList<T>`
