namespace DesignPatternECommerce.Entities
{
    public class SaleSection
    {
        public int SaleSectionId { get; set; }
        public string SubTitle { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime EndDate { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string BackgroundImageUrl { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}