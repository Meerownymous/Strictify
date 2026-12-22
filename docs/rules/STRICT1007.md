# STRICT1007: Everything is public or private

| Tolerant | Harsh |
| --- | --- |
| warning | error |

Whoever uses our code can name, hold and compose every object in it. An `internal` class forces them to copy it once
they need it elsewhere. A `protected` member ties two classes together, and we can only change both at once.

```csharp
// Breaks the rule
internal abstract class Report
{
    protected abstract string Title();
}

// Follows it: the title is an object of its own
public sealed class TitledReport(ITitle title) : IReport
{
    public string Text() => title.Text();
}
```

A class without a keyword is `internal`, so the rule asks for `public` there as well. It also reports `file`,
`protected internal`, `private protected` and an accessor with one of these words.

## What passes

- An `override`, whose base class has set the keyword
- The primary constructor of an abstract class, which the language makes `protected`
- A finalizer, and the class that the compiler makes of top-level statements
