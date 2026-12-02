using DesignPatternECommerce.Entities;

namespace DesignPatternECommerce.DesignPatterns.ChainOfResponsibility
{
    public class ProductPriceValidator : ProductValidationHandler
    {
        public override (bool IsValid, string ErrorMessage) Validate(Product product)
        {
            if (product.Price <= 0)
            {
                return (false, "Ürün fiyatı 0 TL veya altında olamaz!");
            }

            return NextHandler != null ? NextHandler.Validate(product) : (true, string.Empty);
        }
    }
}