using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InventoryKeepApi.Models
{
    public class Product
    {
         [Key]
        public int ProductId { get; set; }
        public int CompanyId { get; set; }
        public string ProductNumber { get; set; }  // barcode
        public string Name { get; set; }
        public string Make { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }

        // Navigation property for company
        public Company? Company { get; set; }

        // Navigation property for inventory
        public ICollection<Inventory> Inventory { get; set; } = new List<Inventory>();
    }
}
