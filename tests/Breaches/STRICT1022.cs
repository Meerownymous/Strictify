namespace Breaches.STRICT1022;

public sealed class Post
{
    public bool IsText(object post) => post is string;
}
