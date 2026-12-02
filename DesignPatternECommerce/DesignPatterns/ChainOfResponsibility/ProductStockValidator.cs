using DesignPatternECommerce.Entities;

namespace DesignPatternECommerce.DesignPatterns.ChainOfResponsibility
{
    public class ProductStockValidator : ProductValidationHandler
    {
        public override (bool IsValid, string ErrorMessage) Validate(Product product)
        {
            if (product.Stock < 0)
            {
                return (false, "Stok miktarı negatif bir değer olamaz!");
            }

            return NextHandler != null ? NextHandler.Validate(product) : (true, string.Empty);
        }
    }
}