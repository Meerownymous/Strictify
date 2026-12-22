namespace Passes.STRICT1011;

// The interface of a package counts as a value.
public sealed record Upload(string Title, Facts.IFact Checked);
