namespace Breaches.STRICT2004;

public sealed class Discount(decimal total)
{
    public decimal Rate()
        => total / 100;
}
