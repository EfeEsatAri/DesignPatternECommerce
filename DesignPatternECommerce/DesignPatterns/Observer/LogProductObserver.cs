using DesignPatternECommerce.Entities;
using System.Diagnostics;

namespace DesignPatternECommerce.DesignPatterns.Observer
{
    public class LogProductObserver : IProductObserver
    {
        public void ProductChanged(Product product, string actionType)
        {
            Debug.WriteLine($"[LOG - {DateTime.Now:yyyy-MM-dd HH:mm:ss}] İşlem: {actionType} | Ürün ID: {product.ProductId} | Ürün Adı: {product.ProductName} | Birim Fiyat: {product.Price} TL ({product.Unit})");
        }
    }
}