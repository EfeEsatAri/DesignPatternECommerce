using DesignPatternECommerce.Entities;

namespace DesignPatternECommerce.DesignPatterns.ChainOfResponsibility
{
    public abstract class ProductValidationHandler
    {
        protected ProductValidationHandler? NextHandler;

        public ProductValidationHandler SetNext(ProductValidationHandler nextHandler)
        {
            NextHandler = nextHandler;
            return nextHandler;
        }

        public abstract (bool IsValid, string ErrorMessage) Validate(Product product);
    }
}