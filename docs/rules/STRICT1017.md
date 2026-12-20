# STRICT1017: A OneOf is answered with Match

| Tolerant | Harsh |
| --- | --- |
| warning | error |

A `OneOf` of the NuGet package `OneOf` holds one of several outcomes. We want every outcome handled where it is read.
`Match` asks for a function for each case, so the compiler reports a missing one. `IsT0`, `AsT0` and `TryPickT0` read
one case and skip the others.

```csharp
// Breaks the rule
public decimal Total(OneOf<Invoice, NoInvoice> answer) =>
    answer.IsT0 ? answer.AsT0.Total : 0m;

// Follows it
public decimal Total(OneOf<Invoice, NoInvoice> answer) =>
    answer.Match(invoice => invoice.Total, _ => 0m);
```

The rule covers a class that derives from `OneOfBase` too. A member of another type passes, whatever its name.
