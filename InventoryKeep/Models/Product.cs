namespace InventoryKeep.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public int CompanyId { get; set; }
        public string ProductNumber { get; set; }  // barcode
        public string Name { get; set; }
        public string Make { get; set; }
        public int Quantity { get; set; } = 0;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        
         public Company? Company { get; set; }
    }
}