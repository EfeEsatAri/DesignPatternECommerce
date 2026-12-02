namespace DesignPatternECommerce.Entities
{
    public class QualitySection
    {
        public int QualitySectionId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string IconUrl { get; set; } = string.Empty;

        public string Position { get; set; } = "Left";

        public bool IsActive { get; set; } = true;
    }
}
