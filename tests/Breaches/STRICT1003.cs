namespace Breaches.STRICT1003;

public sealed class FilePosts
{
    public string[] Titles() => System.IO.Directory.GetFiles("posts");
}
