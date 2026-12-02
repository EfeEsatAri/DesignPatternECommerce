namespace DesignPatternECommerce.Entities
{
    public class Order
    {
        public int OrderId { get; set; }
        public int AppUserId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public decimal RawTotal { get; set; }
        public decimal FinalTotal { get; set; }

        public AppUser? AppUser { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new();
    }
}