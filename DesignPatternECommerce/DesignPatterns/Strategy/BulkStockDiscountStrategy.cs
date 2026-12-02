using DesignPatternECommerce.Entities;

namespace DesignPatternECommerce.DesignPatterns.Strategy
{
    public class BulkStockDiscountStrategy : IDiscountStrategy
    {
        public string StrategyName => "Toplu Stok Erişimi İndirimi (%20)";

        public decimal CalculateFinalPrice(Product product)
        {
            // Stok 50 veya üzerindeyse %20 indirim yap
            if (product.Stock >= 50)
            {
                return product.Price * 0.80m;
            }

            return product.Price;
        }
    }
}