namespace Passes.STRICT4001;

// A package delivers this interface, and the .editorconfig lists it.
public sealed class IsPaid() : Facts.FactEnvelope(() => true);

public sealed class Lease : System.IDisposable
{
    public void Dispose() { }
}

// The base class of a package brings an interface that nobody here chose.
public sealed class PaymentOutcome(OneOf.OneOf<string, int> outcome) : OneOf.OneOfBase<string, int>(outcome);
