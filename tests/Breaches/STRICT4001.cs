namespace Breaches.STRICT4001;

public interface IOrders { int Count(); }

public sealed class Shelf : IOrders
{
    public int Count() => 0;
}
