namespace Breaches.STRICT1018;

public sealed class Post
{
    public object Made() => System.Activator.CreateInstance(typeof(Post));
}
