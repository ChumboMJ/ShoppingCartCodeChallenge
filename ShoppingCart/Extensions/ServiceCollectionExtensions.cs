using Microsoft.Extensions.DependencyInjection;
using ShoppingCart.DiscountPolicies;
using ShoppingCart.DiscountRules;
using ShoppingCart.Enums;
using ShoppingCart.Interfaces;
using ShoppingCart.Models;
using ShoppingCart.Services;

namespace ShoppingCart.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddShoppingCartServices(this IServiceCollection services)
    {
        var christmasTiers = new[]
        {
            new SeasonalDiscountTier(new MonthDay(Month.December, 1),  new MonthDay(Month.December, 14), 0.20m),
            new SeasonalDiscountTier(new MonthDay(Month.December, 15), new MonthDay(Month.December, 25), 0.60m),
            new SeasonalDiscountTier(new MonthDay(Month.December, 26), new MonthDay(Month.December, 31), 0.90m)
        };

        services.AddScoped<ICheckoutCalculator, CheckoutCalculator>();
        return services;
    }
}