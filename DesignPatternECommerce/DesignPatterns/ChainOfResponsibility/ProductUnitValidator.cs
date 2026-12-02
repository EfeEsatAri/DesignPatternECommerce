using DesignPatternECommerce.Entities;

namespace DesignPatternECommerce.DesignPatterns.ChainOfResponsibility
{
    public class ProductUnitValidator : ProductValidationHandler
    {
        public override (bool IsValid, string ErrorMessage) Validate(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Unit))
            {
                return (false, "Satış birimi (Kg, Demet vb.) belirtilmelidir!");
            }

            return NextHandler != null ? NextHandler.Validate(product) : (true, string.Empty);
        }
    }
}