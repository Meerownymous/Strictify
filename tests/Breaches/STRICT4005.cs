namespace Breaches.STRICT4005;

public sealed class Billing(System.Func<int, string> convert)
{
    public string Invoice() => convert(1);
}
