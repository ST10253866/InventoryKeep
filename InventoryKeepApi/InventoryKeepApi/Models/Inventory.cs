using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryKeepApi.Models
{
    public class Inventory
    {
        [Key]
        public int InventoryId { get; set; }

        [Required]
        public int Quantity { get; set; } = 0;

        // Product reference
        [ForeignKey("Product")]
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        // Shelf reference
        [ForeignKey("Rack")]
        public int RackId { get; set; }  // points to Rack now
        public Rack Rack { get; set; }
    }
    
}
