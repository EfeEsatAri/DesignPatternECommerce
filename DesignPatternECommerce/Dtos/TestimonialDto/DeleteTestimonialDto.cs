namespace DesignPatternECommerce.Dtos.TestimonialDto
{
    public class DeleteTestimonialDto
    {
        public int TestimonialId { get; set; }
        public string NameSurname { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}
