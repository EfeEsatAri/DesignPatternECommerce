using DesignPatternECommerce.Entities;

namespace DesignPatternECommerce.DesignPatterns.Observer
{
    public class ProductSubject
    {
        private readonly List<IProductObserver> _observers = new();

        // Gözlemci ekleme (Subscribe)
        public void RegisterObserver(IProductObserver observer)
        {
            _observers.Add(observer);
        }

        // Gözlemci çıkarma (Unsubscribe)
        public void RemoveObserver(IProductObserver observer)
        {
            _observers.Remove(observer);
        }

        // Tüm gözlemcileri tetikleme (Notify)
        public void NotifyObservers(Product product, string actionType)
        {
            foreach (var observer in _observers)
            {
                observer.ProductChanged(product, actionType);
            }
        }
    }
}