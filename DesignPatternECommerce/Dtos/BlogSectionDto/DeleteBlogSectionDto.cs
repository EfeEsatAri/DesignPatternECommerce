namespace DesignPatternECommerce.Dtos.BlogSectionDto
{
    public class DeleteBlogSectionDto
    {
        public int BlogSectionId { get; set; }
        public string SubTitle { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public int CommentCount { get; set; }
    }
}
