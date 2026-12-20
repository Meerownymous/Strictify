# STRICT4004: A name leaves the word type out

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want a name to say what the thing is. The signature already says that something is a type, so the word repeats it
and the reader still asks what is meant.

```csharp
// Breaks the rule
public void Print(IInvoice[] types) { }

// Follows it
public void Print(IInvoice[] invoices) { }
```

The rule reads the name of everything that the code declares, from a class down to the parameter of a lambda.

## What passes

- A media type, content type or MIME type: `MediaType`, `contentType`, `mimeType`, `MEDIA_TYPE`.
- Another word that begins the same way, such as `typed` or `TypeScript`.
- A name that a base class or an interface gives. The rule reports it once, where it was chosen.
