# STRICT1016: The code holds no null

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We do not want to ask at every step whether a value is there. Each check concedes that null might come, so the rule
reports the `null` in `is null` and in `!= null` too. A `OneOf` of the NuGet package `OneOf` names the missing case, and
`Match` makes the caller handle it.

```csharp
// Breaks the rule
public Invoice? Invoice(Guid orderId) =>
    paid.Contains(orderId)
        ? new Invoice(orderId)
        : null;

// Follows it
public OneOf<Invoice, NoInvoice> Invoice(Guid orderId) =>
    paid.Contains(orderId)
        ? new Invoice(orderId)
        : new NoInvoice(orderId);
```

## Null at the border of a third-party API

Some libraries answer null or ask for it. One statement checks the value there and replaces it at once. A pragma marks
that statement, and a comment names the API:

```csharp
private static OneOf<Order, NoOrder> Parsed(Order? order) =>
    // System.Text.Json answers null for the JSON literal null.
#pragma warning disable STRICT1016
    order == null ? new NoOrder() : order;
#pragma warning restore STRICT1016
```

The signs `??` and `!` have rules of their own: [STRICT1023](STRICT1023.md) and [STRICT1024](STRICT1024.md).
