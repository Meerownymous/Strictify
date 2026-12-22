namespace Breaches.STRICT1009;

public sealed record Invoice(decimal Net)
{
    public decimal Gross() => Net * 1.19m;
}
