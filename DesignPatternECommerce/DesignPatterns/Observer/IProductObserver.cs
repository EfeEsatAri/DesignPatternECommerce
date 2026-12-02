using DesignPatternECommerce.Entities;

namespace DesignPatternECommerce.DesignPatterns.Observer
{
    public interface IProductObserver
    {
        void ProductChanged(Product product, string actionType);
    }
}