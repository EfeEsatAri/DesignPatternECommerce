namespace DesignPatternECommerce.Entities
{
    public class BlogSection
    {
        public int BlogSectionId { get; set; }
        public string SubTitle { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;

        public string Author { get; set; } = "Admin";

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public int CommentCount { get; set; } = 0;

        public bool IsActive { get; set; } = true;
    }
}