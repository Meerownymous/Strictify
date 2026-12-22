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
        Assert.Equal(
            7,
            new GivenCart()
                .Total()
        );
}
```

A test class is one that declares a test of xunit. The rule reports what else it declares, public or private: a method,
a nested class, a constant, a field, a property and a constructor.

## What passes

An explicit implementation of an interface passes, as `Task IAsyncLifetime.InitializeAsync()`. Only xunit calls it
there, and no test can.

## Where the rest goes

- What one test needs stands in that test.
- What several tests need is a class of its own beside them, named for what it is: `GivenCart`.
- The data of a theory has a class of its own too, and the theory names it:

```csharp
public sealed class GivenPrices() : TheoryData<int>(3, 4);

public sealed class PriceTests
{
    [Theory]
    [ClassData(typeof(GivenPrices))]
    public void Price_IsPayable(int price) =>
        Assert.True(price > 0);
}
```

## What a fixture does

A fixture sets something up ahead of the tests and clears it away behind them. Here the test makes the object that it
needs, so a reader sees it there, and no test finds what another one left:

```csharp
[Fact]
public async Task Count_StartsAtZero()
{
    await using var orders = new GivenOrders();
    Assert.Equal(0, await orders.Count());
}
```

Some objects come from xunit by the constructor alone, such as its output or a fixture that several classes share. A
pragma with the reason marks that constructor:

```csharp
// xunit hands its output to a constructor alone.
#pragma warning disable STRICT5001
public sealed class CartTests(ITestOutputHelper output)
#pragma warning restore STRICT5001
{
    [Fact]
    public void Total_IsWrittenDown() =>
        output.WriteLine("7");
}
```
