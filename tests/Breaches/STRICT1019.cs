namespace Breaches.STRICT1019;

public interface IPost { int Size(); }

public sealed class RamPost : IPost
{
    public int Size() => 0;
}

public sealed class Posts
{
    public System.Collections.Generic.List<RamPost> All() => new();
}
