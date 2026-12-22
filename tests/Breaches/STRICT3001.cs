namespace Breaches.STRICT3001;

public sealed class Discount(decimal total)
{
    public decimal Rate()
    {
        if (total > 100)
            return 0.1m;
        return 0m;
    }
}
