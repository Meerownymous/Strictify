# STRICT1006: An interface declares members

| Tolerant | Harsh |
| --- | --- |
| warning | error |

An empty interface only marks a class. A caller that takes it can ask nothing of it, and has to test for the class
behind it. We want a caller to work with what it is handed.

```csharp
// Breaks the rule
public interface IPayment { }

// Follows it: every payment can be run
public interface IPayment
{
    void Run();
}
```

The rule also reports an interface that holds only constants, static fields or nested classes. An object behind it still
answers nothing.

## What passes

An interface with at least one method, property or event of its own. [STRICT1010](STRICT1010.md) reports the property.
