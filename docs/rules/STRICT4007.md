# STRICT4007: Nothing is named Handler, Producer or Factory

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want a name to say what an object is. These three words say that it does something, and the reader still asks what.
The name of its interface has the answer, and a word in front sets it apart.

```csharp
// Breaks the rule
public sealed class PaymentHandler : IPayment { }

// Follows it
public sealed class RetryingPayment : IPayment { }
```

The rule reads the end of the name of each class, struct, record, interface, enumeration and delegate. The delegate of an
event passes with the ending `EventHandler`, for .NET asks for it.
