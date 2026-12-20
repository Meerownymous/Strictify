# STRICT1019: A type argument is an interface or a record

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to swap one class for another without touching the code around it. A `List<RamPost>` takes one class alone, and
a `List<IPost>` takes every post. A record is pure data with nothing to swap, so it stands for itself.

```csharp
// Breaks the rule
public List<RamPost> Drafts() => drafts;

// Follows it
public List<IPost> Drafts() => drafts;
```

## What passes

- Structs, enums and delegates pass, and so do the classes of packages and of the SDK: `List<string>`.
- A class may name itself in its contract: `class Price : IEquatable<Price>`.
- An exception and an attribute pass, for C# asks for a class there: `Assert.Throws<PaymentDeclinedException>(…)`.

A class of a project that you reference belongs to your code, so the rule reports it.

## A library that asks for the class

Some libraries want the class itself, as `ILogger<FilePosts>` does. A pragma with the reason marks that place:

```csharp
// The logger names its entries after the class.
#pragma warning disable STRICT1019
public sealed class FilePosts(ILogger<FilePosts> log) : IPosts;
#pragma warning restore STRICT1019
```
