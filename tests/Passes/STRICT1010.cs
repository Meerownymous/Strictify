namespace Passes.STRICT1010;

// The interface of a package defines the public member.
public sealed class Signed : Facts.IFact
{
    public bool Holds() => true;
}

public sealed class SignedTests
{
    [Xunit.Theory]
    [Xunit.InlineData(true)]
    public void Signed_Holds(bool held) => Xunit.Assert.Equal(held, new Signed().Holds());
}
