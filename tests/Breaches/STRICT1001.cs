namespace Breaches.STRICT1001;

public static class Tax
{
    public const decimal RATE = 0.19m;

    public static decimal Gross(decimal net) => net * (1 + RATE);
}
