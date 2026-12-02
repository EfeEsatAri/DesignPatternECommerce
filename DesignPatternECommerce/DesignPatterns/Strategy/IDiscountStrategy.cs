using DesignPatternECommerce.Entities;

namespace DesignPatternECommerce.DesignPatterns.Strategy
{
    public interface IDiscountStrategy
    {
        decimal CalculateFinalPrice(Product product);

        string StrategyName { get; }
    }
}