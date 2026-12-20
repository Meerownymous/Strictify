namespace Passes.STRICT1003;

// The base class of a package brings the interface.
public sealed class Signed() : Facts.FactEnvelope(() => true);

// The test class of xunit needs none.
public sealed class SignedTests
{
    [Xunit.Fact]
    public void Signed_Holds() => Xunit.Assert.True(new Signed().Holds());
}
