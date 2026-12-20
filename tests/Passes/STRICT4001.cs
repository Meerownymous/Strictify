namespace Passes.STRICT4001;

// A package delivers this interface, and the .editorconfig lists it.
public sealed class IsPaid() : Facts.FactEnvelope(() => true);

public sealed class Lease : System.IDisposable
{
    public void Dispose() { }
}
