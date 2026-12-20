namespace Breaches.STRICT1013;

public interface IOrders
{
    string Order(int number);

    string[] Open();

    string[] Paid();

    string[] Overdue();

    void Save(string order);

    void Remove(int number);
}
