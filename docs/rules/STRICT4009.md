# STRICT4009: A name holds four words at most

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want a name to be read at a glance, and a reader takes in four words at once. The folder and the signature carry the
rest, so a longer name mostly repeats them.

```csharp
// Breaks the rule: the parameter says whose invoices
public sealed class PostgresOverdueInvoicesByCustomerQuery(
    Guid customerId
) : IQuery { }

// Follows it
public sealed class PostgresOverdueInvoicesQuery(
    Guid customerId
) : IQuery { }
```

A run of capitals is one word, and a number belongs to the word before it. `Utf8JsonOrders` has three words.

## What passes

- The name of a test that xunit runs, for it is a sentence.
- The `Tests` of a test class and the `I` of an interface, which count for nothing.
- A name that a base class or an interface gives. The rule reports it once, where it was chosen.
