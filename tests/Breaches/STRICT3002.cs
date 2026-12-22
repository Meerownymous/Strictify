namespace Breaches.STRICT3002;

public sealed class Invoice(decimal net)
{
    public decimal Total()
    {
        var tax = net * 0.2m;
        return net + tax;
    }
}
