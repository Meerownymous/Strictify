namespace Breaches.STRICT1017;

public sealed class Order
{
    public int Total(OneOf.OneOf<int, string> invoice) => invoice.AsT0;
}
