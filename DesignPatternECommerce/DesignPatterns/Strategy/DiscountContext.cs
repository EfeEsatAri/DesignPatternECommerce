using DesignPatternECommerce.Entities;

namespace DesignPatternECommerce.DesignPatterns.Strategy
{
    public class DiscountContext
    {
        private IDiscountStrategy _strategy;

        public DiscountContext(IDiscountStrategy strategy)
        {
            _strategy = strategy;
        }

        public void SetStrategy(IDiscountStrategy strategy)
        {
            _strategy = strategy;
        }

        public decimal ExecuteStrategy(Product product)
        {
            return _strategy.CalculateFinalPrice(product);
        }
    }
}