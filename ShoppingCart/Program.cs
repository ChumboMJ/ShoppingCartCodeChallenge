using ShoppingCart.DiscountPolicies;
using ShoppingCart.DiscountRules;
using ShoppingCart.Enums;
using ShoppingCart.Helpers;
using ShoppingCart.Interfaces;
using ShoppingCart.Models;
using ShoppingCart.Services;

namespace ShoppingCart;

class Program
{
    static void Main(string[] args)
    {
        var calculator = CreateCheckoutCalculator();

        ChristmasShoppingAtTheGroceryStore(calculator);
        BuyingFood(calculator);
    }

    static ICheckoutCalculator CreateCheckoutCalculator()
    {
        var christmasTiers = new[]
        {
            new SeasonalDiscountTier(new MonthDay(Month.December, 1),  new MonthDay(Month.December, 14), 0.20m),
            new SeasonalDiscountTier(new MonthDay(Month.December, 15), new MonthDay(Month.December, 25), 0.60m),
            new SeasonalDiscountTier(new MonthDay(Month.December, 26), new MonthDay(Month.December, 31), 0.90m)
        };

        var discountRules = new IDiscountRule[]
        {
            new SeasonalDiscountRule(ProductCategory.Christmas, christmasTiers),
            new SeniorHourDiscountRule(ProductCategory.Food, TimeSpan.FromHours(7), new TimeSpan(8, 59, 59), 0.10m),
            new FirstResponderDiscountRule(0.05m)
        };

        IDiscountPolicy discountPolicy = new BestPlusStackableDiscountPolicy();

        return new CheckoutCalculator(discountPolicy, discountRules);
    }

    private static void ChristmasShoppingAtTheGroceryStore(ICheckoutCalculator calculator)
    {
        var cart = new List<CartItem>
        {
            CartItem.CreateUnitPricedItem("Lights", ProductCategory.Christmas, 5.99m, 10),
            CartItem.CreateUnitPricedItem("Tree", ProductCategory.Christmas, 169m, 1),
            CartItem.CreateUnitPricedItem("Ornaments", ProductCategory.Christmas, 8m, 15)
        };

        var total = calculator.Calculate(cart, new CheckoutContext(new DateTime(2020, 11, 30)));

        Console.WriteLine($"Christmas Shopping Total Before Christmas (11/30): {total.ToUsd()}");

        var totalAfterChristmas = calculator.Calculate(cart, new CheckoutContext(new DateTime(2020, 12, 30)));

        Console.WriteLine($"Christmas Shopping Total After Christmas (12/30): {totalAfterChristmas.ToUsd()}");
    }

    private static void BuyingFood(ICheckoutCalculator calculator)
    {
        var cart = new List<CartItem>
        {
            CartItem.CreateWeightPricedItem("Apple", ProductCategory.Food, 3.27m, 0.79m),
            CartItem.CreateWeightPricedItem("Scallop", ProductCategory.Food, 18m, 1.5m),
            CartItem.CreateUnitPricedItem("Salad", ProductCategory.Food, 6.99m, 1),
            CartItem.CreateWeightPricedItem("Ground Beef", ProductCategory.Food, 7.99m, 1.5m),
            CartItem.CreateUnitPricedItem("Red Wine", ProductCategory.Food, 25.99m, 1)
        };

        var total = calculator.Calculate(cart, new CheckoutContext(new DateTime(2020, 11, 30)));

        Console.WriteLine($"Food Shopping Total (11/30): {total.ToUsd()}");

        var seniorHourTotal = calculator.Calculate(
            cart,
            new CheckoutContext(new DateTime(2020, 11, 30, 7, 11, 0), CustomerGroup.Senior));

        Console.WriteLine($"Senior Hour Food Shopping Total (11/30, 7:11 AM): {seniorHourTotal.ToUsd()}");
    }
}