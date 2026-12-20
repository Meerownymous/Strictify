# STRICT5002: A test asserts once

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want a failing test to name the one promise that broke. The first assertion that fails ends the test, so a second
one would stay silent about its own promise.

```csharp
// Breaks the rule
[Fact]
public void Cart_IsFilled()
{
    Assert.Equal(2, cart.Count());
    Assert.Equal(7, cart.Total());
}

// Follows it
[Fact]
public void Count_IsThatOfItsItems() =>
    Assert.Equal(
        2,
        new GivenCart()
            .Count()
    );

[Fact]
public void Total_AddsUpItsItems() =>
    Assert.Equal(
        7,
        new GivenCart()
            .Total()
    );
```

## What counts

- Each call of a method of `Xunit.Assert`.
- Each call of a helper that asserts, however deep in the project of the test, and of a local function that does.
- `Assert.Multiple` together with each assertion in it.
- Each `Verify` method of the packages that test a Roslyn analyzer.

## What counts for nothing

- An assertion that hands its value to another one: `Assert.Equal(3, Assert.Single(prices))` asserts once.
- The assertions about each element within `Assert.All` and `Assert.Collection`.
- `Assert.Skip` and its siblings, for they leave the test out.
- A helper in another project or in a package that asserts, for the rule reads the code of the test's own project.
