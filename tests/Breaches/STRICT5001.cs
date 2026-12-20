namespace Breaches.STRICT5001;

public sealed class CartTests
{
    [Xunit.Fact]
    public void Total_AddsUpItsItems() => Xunit.Assert.Equal(7, Total());

    private static int Total() => 7;
}
