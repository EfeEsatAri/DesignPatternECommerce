namespace DesignPatternECommerce.Models
{
    public class AdminUserOrderViewModel
    {
            public int UserId { get; set; }
            public string FullName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public List<AdminUserOrderVm> Orders { get; set; } = new();
       
    }
    public class AdminUserOrderItemVm
    {
        public string ProductName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountedUnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }
    public class AdminUserOrderVm
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal RawTotal { get; set; }
        public decimal FinalTotal { get; set; }
        public List<AdminUserOrderItemVm> Items { get; set; } = new();
    }
}
