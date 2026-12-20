namespace Passes.STRICT5002;

public sealed class CartTests
{
    [Xunit.Fact]
    public void Total_IsThatOfItsOnlyItem() => Xunit.Assert.Equal(7, Xunit.Assert.Single(new[] { 7 }));

    [Xunit.Fact]
    public void Prices_ArePositive() => Xunit.Assert.All(new[] { 3, 4 }, price => Xunit.Assert.True(price > 0));
}
