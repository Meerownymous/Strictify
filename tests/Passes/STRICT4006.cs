namespace Passes.STRICT4006;

public interface IPosts { int Count(); }

// The .editorconfig lists the method.
public interface IModeration { IPosts Posts(IPosts posts); }
