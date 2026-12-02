namespace DesignPatternECommerce.Dtos.QualitySectionDto
{
    public class UpdateQualitySectionDto
    {
        public int QualitySectionId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string IconUrl { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
    }
}
