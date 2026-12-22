namespace Breaches.STRICT4006;

public interface IPosts { int Count(); }

public interface IModeration { IPosts Posts(IPosts posts); }
