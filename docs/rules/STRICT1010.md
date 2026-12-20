# STRICT1010: A public member is defined by an interface

| Tolerant | Harsh |
| --- | --- |
| warning | error |

A caller knows an object by its interface. A public method that the interface leaves out can only be called by someone
who knows the class. A getter hands out what the object holds, and then the work on it spreads over its callers.

```csharp
// Breaks the rule
public sealed class Cart(decimal[] prices) : ICart
{
    public decimal[] Prices { get; } = prices;
}

// Follows it: the cart does the sum, and ICart declares it
public sealed class Cart(decimal[] prices) : ICart
{
    public decimal Total() => prices.Sum();
}
```

In a class or struct the rule reports each public method, property, field, constant and event that no interface defines.
In a record it reports public behaviour. In an interface it reports each property.

## What passes

- Constructors, and an `override`
- The values of a record
- Tests of xunit and extension methods
- A property that an interface of .NET or of a package asks for, such as `Count`
- The properties and fields of an attribute, the members of a `ref struct`, and `Main`
