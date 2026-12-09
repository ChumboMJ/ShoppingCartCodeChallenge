using ShoppingCart.Enums;
using ShoppingCart.Models;
using ShoppingCart.Pricing;

namespace ShoppingCart.Tests.Models;

public class CartItemTests
{
    [Fact]
    public void CreateUnitPricedItem_CalculatesSubtotalByQuantity()
    {
        var item = CartItem.CreateUnitPricedItem("Lights", ProductCategory.Christmas, 5.99m, 10);

        Assert.Equal("Lights", item.ProductName);
        Assert.Equal(ProductCategory.Christmas, item.ProductCategory);
        Assert.Equal(5.99m, item.UnitPrice);
        Assert.Equal(59.90m, item.CalculateSubtotal());
    }

    [Fact]
    public void CreateWeightPricedItem_CalculatesSubtotalByWeight()
    {
        var item = CartItem.CreateWeightPricedItem("Apple", ProductCategory.Food, 3.27m, 0.79m);

        Assert.Equal("Apple", item.ProductName);
        Assert.Equal(ProductCategory.Food, item.ProductCategory);
        Assert.Equal(3.27m, item.UnitPrice);
        Assert.Equal(2.5833m, item.CalculateSubtotal());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyOrWhitespaceName_ThrowsArgumentException(string name)
    {
        Assert.Throws<ArgumentException>(() =>
            new CartItem(name, ProductCategory.General, 5.00m, new UnitPricing(1)));
    }

    [Fact]
    public void Constructor_InvalidProductCategory_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new CartItem("Lights", (ProductCategory)99, 5.99m, new UnitPricing(1)));
    }

    [Fact]
    public void Constructor_NegativeUnitPrice_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new CartItem("Lights", ProductCategory.Christmas, -0.01m, new UnitPricing(1)));
    }

    [Fact]
    public void Constructor_NullMeasure_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new CartItem("Lights", ProductCategory.Christmas, 5.99m, null!));
    }
}
