# STRICT1005: An interface member has no body

| Tolerant | Harsh |
| --- | --- |
| warning | error |

An interface says what a caller can ask for, and a class says how it is done. A body in the interface hides in every
class that does not replace it. We read such a class and miss a part of what it does.

```csharp
// Breaks the rule
public interface IInvoice
{
    decimal Net();
    decimal Gross() => Net() * 1.19m;
}

// Follows it: the class decides on the tax
public interface IInvoice
{
    decimal Net();
    decimal Gross();
}
```

Several classes that share the same body can wrap one class that holds it. The rule reports methods, operators,
properties and events.

## What passes

- A member without a body, `static abstract` included
- A constant and a nested record
