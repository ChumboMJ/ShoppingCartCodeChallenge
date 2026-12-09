using Microsoft.Extensions.DependencyInjection;
using ShoppingCart.Enums;
using ShoppingCart.Extensions;
using ShoppingCart.Helpers;
using ShoppingCart.Interfaces;
using ShoppingCart.Models;

namespace ShoppingCart;

class Program
{
    static void Main(string[] args)
    {
        using var serviceProvider = new ServiceCollection()
            .AddShoppingCartServices()
            .BuildServiceProvider();

        var calculator = serviceProvider.GetRequiredService<ICheckoutCalculator>();
        
        ChristmasShoppingAtTheGroceryStore(calculator);
        BuyingFood(calculator);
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