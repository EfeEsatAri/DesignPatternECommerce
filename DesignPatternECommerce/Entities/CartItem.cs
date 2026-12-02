namespace DesignPatternECommerce.Entities
{
    public class CartItem
    {
        public int CartItemId { get; set; }
        public int AppUserId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        public AppUser? AppUser { get; set; }
        public Product? Product { get; set; }
    }
}