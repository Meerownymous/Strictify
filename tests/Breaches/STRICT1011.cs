namespace Breaches.STRICT1011;

public interface IAuthor { string Name(); }

public sealed record Draft(string Title, IAuthor Author);
