using DesignPatternECommerce.Entities;

namespace DesignPatternECommerce.DesignPatterns.Strategy
{
    public class NoDiscountStrategy : IDiscountStrategy
    {
        public string StrategyName => "Standart Fiyat (İndirim Yok)";

        public decimal CalculateFinalPrice(Product product)
        {
            return product.Price;
        }
    }
}