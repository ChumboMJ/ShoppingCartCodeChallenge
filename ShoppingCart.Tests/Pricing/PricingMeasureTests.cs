using ShoppingCart.Pricing;

namespace ShoppingCart.Tests.Pricing;

public class PricingMeasureTests
{
    [Fact]
    public void UnitPricing_PositiveQuantity_CalculatesSubtotal()
    {
        var pricing = new UnitPricing(4);

        Assert.Equal(4, pricing.Quantity);
        Assert.Equal(39.96m, pricing.CalculateSubtotal(9.99m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void UnitPricing_NonPositiveQuantity_ThrowsArgumentOutOfRangeException(int quantity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new UnitPricing(quantity));
    }

    [Fact]
    public void WeightPricing_PositiveWeight_CalculatesSubtotal()
    {
        var pricing = new WeightPricing(1.5m);

        Assert.Equal(1.5m, pricing.Weight);
        Assert.Equal(27.0m, pricing.CalculateSubtotal(18m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1.5)]
    public void WeightPricing_NonPositiveWeight_ThrowsArgumentOutOfRangeException(decimal weight)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new WeightPricing(weight));
    }
}
