namespace Breaches.STRICT1012;

public interface INumbers { int Next(); }

public sealed class InvoiceNumbers : INumbers
{
    private static int last;

    public int Next() => last++;
}
