namespace Breaches.STRICT2003;

public sealed class Discount(decimal total)
{
    public decimal Rate() =>
        total > 100 ? 0.1m
            : 0m;
}
