# STRICT1015: An interface member and an extension method carry a doc comment

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want a caller to know what a member answers without reading its classes. The comment stands at the interface, once
for every class behind it. An extension method has no interface, so its comment stands at the method.

```csharp
// Breaks the rule
public interface IPosts
{
    Post Post(Guid id);
}

// Follows it
public interface IPosts
{
    /// <summary>The post, or a KeyNotFoundException.</summary>
    Post Post(Guid id);
}
```

The rule asks for public methods, properties, indexers and events. A project without a documentation file is read the
same way.

## What passes

- A class member that implements an interface member needs no comment of its own.
- An override and every other method of a class pass.
- A partial method needs one comment, at its declaration or at its body.
