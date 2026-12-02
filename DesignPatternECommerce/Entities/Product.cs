namespace DesignPatternECommerce.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty; 
        public decimal Price { get; set; }                     
        public int Stock { get; set; }                        
        public string Unit { get; set; } = "Kg";               
        public bool IsOrganic { get; set; } = true;          
        public string ImageUrl { get; set; } = string.Empty;    


        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
