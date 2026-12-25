namespace Passes.STRICT4008;

/// <summary>A cart.</summary>
/// <remarks>The .editorconfig lists it. Its remarks may hold several sentences.</remarks>
public interface ICart { int Count(); }

/// <summary>A shelf where the orders of a customer lie, as in <c>Add(order); Pay(); // None where it fails</c>.</summary>
public interface IShelf { int Count(); }
