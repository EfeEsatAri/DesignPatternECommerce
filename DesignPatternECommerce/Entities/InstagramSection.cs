namespace DesignPatternECommerce.Entities
{
    public class InstagramSection
    {
        public int InstagramSectionId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;

        public string PostUrl { get; set; } = "#!";

        public bool IsActive { get; set; } = true;
    }
}