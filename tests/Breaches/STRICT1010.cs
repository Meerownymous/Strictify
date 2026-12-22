namespace Breaches.STRICT1010;

public interface ICart { decimal Total(); }

public sealed class Cart(decimal price) : ICart
{
    public decimal Price { get; } = price;

    public decimal Total() => Price;
}
