# STRICT4002: Constants alone are written in capitals

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to see from a name whether its value can change. A `const` is fixed when the code compiles, and capitals say
so wherever it is read. Any other member in capitals would promise the same and break it. The rule reads fields, properties and methods.

```csharp
// Breaks the rule
private const int MaxBodyBytes = 4096;
private readonly int RETRIES = retries;

// Follows it
private const int MAX_BODY_BYTES = 4096;
private readonly int retries = retries;
```

## What passes

- The members of an enumeration.
- A name of one capital letter, such as the `X` of a point.
- A name that a base class or an interface gives, for the class cannot choose it.
