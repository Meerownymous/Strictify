using System;

namespace Breaches.STRICT2005;

public sealed class Discount(decimal total)
{
    public decimal Rate() => Math.Round(Math.Max(total, 100));
}
