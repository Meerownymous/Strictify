namespace Breaches.STRICT1002;

public interface IName { string Name(); }

public interface IAge { int Age(); }

public sealed class Person : IName, IAge
{
    public string Name() => "Ada";

    public int Age() => 36;
}
