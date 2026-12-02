namespace DesignPatternECommerce.Dtos.ProductSectionDto
{
    public class UpdateProductSectionDto
    {
        public int ProductSectionId { get; set; }
        public string Heading { get; set; }
        public string Title { get; set; }
        public string Subheading { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
    }
}
