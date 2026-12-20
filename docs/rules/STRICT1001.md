# STRICT1001: A static class holds extension methods

| Tolerant | Harsh |
| --- | --- |
| warning | error |

A static method cannot be swapped. If we want to test an order without the real tax rate, we hand it another object. A
static class leaves no place for one, so it holds extension methods alone.

```csharp
// Breaks the rule
public static class Tax
{
    public const decimal RATE = 0.19m;
    public static decimal Gross(decimal net) => net * (1 + RATE);
}

// Follows it: another class can stand for the tax
public sealed class GermanTax : ITax
{
    private const decimal RATE = 0.19m;
    public decimal Gross(decimal net) => net * (1 + RATE);
}
```

An extension method spells a composition from left to right, as `posts.Cached()` does. One of them is enough for this
rule. [STRICT1010](STRICT1010.md) reports the public methods beside it that are none.

## What passes

- A class with an extension method, or with a block `extension(…)` of C# 14
- The class whose `Main` starts the program
- A class with tests of xunit
