# STRICT1012: A class has no static field

| Tolerant | Harsh |
| --- | --- |
| warning | error |

All instances share a static field, and none of them shows it. If one test changes it, the next test fails, and nothing
at the second one tells us why. An object that several instances share is handed to each of them.

```csharp
// Breaks the rule
public sealed class InvoiceNumbers : INumbers
{
    private static int last;
    public int Next() => Interlocked.Increment(ref last);
}

// Follows it: whoever builds the numbers decides who shares them
public sealed class InvoiceNumbers(ICounter counter) : INumbers
{
    public int Next() => counter.Next();
}
```

The rule reports a `static readonly` field too. A static property that keeps a value is one as well:
`static int Count { get; set; }`.

## What passes

- A `const`, for it never changes
- A static property that calculates its value: `static int Bytes => 4`
- A field that a source generator writes
