using DesignPatternECommerce.Entities;

namespace DesignPatternECommerce.DesignPatterns.Strategy
{
    public class OrganicDiscountStrategy : IDiscountStrategy
    {
        public string StrategyName => "Organik Ürün Teşvik İndirimi (%15)";

        public decimal CalculateFinalPrice(Product product)
        {
            if (product.IsOrganic)
            {
                // %15 İndirim uygula
                return product.Price * 0.85m;
            }

            return product.Price;
        }
    }
}