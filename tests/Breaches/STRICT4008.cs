namespace Breaches.STRICT4008;

/// <summary>A cart. It holds the orders of a customer.</summary>
public interface ICart { int Count(); }

/// <summary>A shelf of orders; the newest one is first.</summary>
public interface IShelf { int Count(); }

/// <summary>A drawer with one order, or none where it is new.</summary>
public interface IDrawer { int Count(); }
