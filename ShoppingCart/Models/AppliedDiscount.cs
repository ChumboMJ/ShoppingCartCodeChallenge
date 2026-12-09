namespace ShoppingCart.Models;

public readonly record struct AppliedDiscount(decimal Rate, bool IsStackable);