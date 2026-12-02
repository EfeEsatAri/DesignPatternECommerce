namespace DesignPatternECommerce.Dtos.InstagramSectionDto
{
    public class UpdateInstagramSectionDto
    {
        public int InstagramSectionId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string PostUrl { get; set; } = string.Empty;
    }
}
