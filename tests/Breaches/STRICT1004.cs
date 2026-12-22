namespace Breaches.STRICT1004;

public interface IPosts { string[] Titles(); }

public interface IArchive : IPosts { string[] Archived(); }
