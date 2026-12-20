# STRICT1004: An interface inherits no interface

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to learn an interface from one file. If it inherits another one, we have to open that file too, and the next
one above it. Each class also has to implement what all of them declare.

```csharp
// Breaks the rule
public interface IArchive : IPosts
{
    Post[] Archived();
}

// Follows it: the interface declares what its callers need
public interface IArchive
{
    Post[] Archived();
}
```

A caller that needs the posts and the archive takes both, each by its own interface. The rule reports an interface once
for every other one that it names behind its colon.

## What passes

The contracts of .NET that [STRICT1002](STRICT1002.md) lists, such as `IDisposable`. They are plumbing of the language,
and a `using` works only with an interface that inherits it.
