using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryKeepApi.Models
{
    public class Rack
    {
        [Key]
        public int RackId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }  // Rack name, e.g., "Rack A"

        [MaxLength(100)]
        public string? ShelfName { get; set; }  // Optional, keeps old shelf info

        // Foreign key to Warehouse
        [ForeignKey("Warehouse")]
        public int WarehouseId { get; set; }
        public Warehouse Warehouse { get; set; }

        // Inventory items stored in this rack/shelf
        public ICollection<Inventory> Inventory { get; set; } = new List<Inventory>();
    }
}