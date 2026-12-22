namespace Breaches.STRICT1005;

public interface IInvoice
{
    decimal Net();

    decimal Gross() => Net() * 1.19m;
}
