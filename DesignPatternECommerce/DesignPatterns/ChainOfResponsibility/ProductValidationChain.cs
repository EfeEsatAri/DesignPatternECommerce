using DesignPatternECommerce.Entities;

namespace DesignPatternECommerce.DesignPatterns.ChainOfResponsibility
{
    public class ProductValidationChain
    {
        public static (bool IsValid, string ErrorMessage) BuildAndValidate(Product product)
        {
            var nameValidator = new ProductNameValidator();
            var priceValidator = new ProductPriceValidator();
            var stockValidator = new ProductStockValidator();
            var unitValidator = new ProductUnitValidator();

            // Zinciri sırayla bağlıyoruz: Name -> Price -> Stock -> Unit
            nameValidator
                .SetNext(priceValidator)
                .SetNext(stockValidator)
                .SetNext(unitValidator);

            // Zinciri ilk halkadan başlatıyoruz
            return nameValidator.Validate(product);
        }
    }
}