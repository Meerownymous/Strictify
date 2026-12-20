# STRICT4005: A function is named for what it makes of what

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to know from a name what goes into a function and what comes out. A function handed over carries no
documentation, so `convert` sends the reader back to its declaration.

```csharp
// Breaks the rule
public sealed class OrderBilling(
    Func<IOrders, IInvoices> convert
) : IBilling { }

// Follows it
public sealed class OrderBilling(
    Func<IOrders, IInvoices> ordersAsInvoices
) : IBilling { }
```

The rule reads parameters and fields that are a `Func` of one thing to another, its result in a `Task` included.

## What passes

| The function | An example |
| --- | --- |
| answers a fact, at once or in a task | `Func<Invoice, bool> overdue`, `Func<Invoice, Task<bool>> paid` |
| acts | `Func<Invoice, Task> sent` |
| takes nothing, or several things | `Func<DateTime> now`, `Func<int, int, int> sum` |
| gives what its caller picks | `Func<Invoice, T> answer` |

A parameter whose name a base class or an interface gives passes as well, for the class cannot choose it.
