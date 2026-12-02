using DesignPatternECommerce.Entities;

namespace DesignPatternECommerce.DesignPatterns.ChainOfResponsibility
{
    public class ProductNameValidator : ProductValidationHandler
    {
        public override (bool IsValid, string ErrorMessage) Validate(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.ProductName))
            {
                return (false, "Ürün adı boş geçilemez!");
            }

            if (product.ProductName.Length < 2)
            {
                return (false, "Ürün adı en az 2 karakter olmalıdır!");
            }

            return NextHandler != null ? NextHandler.Validate(product) : (true, string.Empty);
        }
    }
}