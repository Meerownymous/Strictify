# STRICT1013: An interface has at most five methods

| Tolerant | Harsh |
| --- | --- |
| warning | error |

A class has to implement every method of its interface, and a reader has to know them all. With many methods most
callers use a few, and a small class for a test grows long. We keep an interface to five methods.

```csharp
// Breaks the rule
public interface IOrders
{
    Order Order(Guid id);
    Order[] Open();
    Order[] Paid();
    Order[] Overdue();
    void Save(Order order);
    void Remove(Guid id);
}

// Follows it: one method takes what to look for
public interface IOrders
{
    Order Order(Guid id);
    Order[] Matching(OrderFilter filter);
    void Save(Order order);
    void Remove(Guid id);
}
```

Another way is to split the interface by its callers, such as those that read and those that change. Each overload
counts as a method of its own.

## What passes

- Properties and events, which do not count here
- A class with any number of methods
