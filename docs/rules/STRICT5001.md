# STRICT5001: A test class holds only tests

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to see all cases of a class at once when we open its tests. A helper among them hides the cases, and a field
lets one test depend on another.

```csharp
// Breaks the rule
public sealed class CartTests
{
    [Fact]
    public void Total_AddsUpItsItems() =>
        Assert.Equal(7, Filled().Total());

    private static Cart Filled() => new(3, 4);
}

// Follows it
public sealed class CartTests
{
    [Fact]
    public void Total_AddsUpItsItems() =>
        Assert.Equal(7, new GivenCart().Total());
}
```

A test class is one that declares a test of xunit. The rule reports every other member that it declares: a method, a
nested class, a constant, a field, a property and a constructor. It reports them whether they are public or private.

## Where the rest goes

- What one test needs stands in that test.
- What several tests need is a class of its own beside them, named for what it is: `GivenCart`.
- The data of a theory has a class of its own too: `[MemberData(nameof(Prices.All), MemberType = typeof(Prices))]`.
