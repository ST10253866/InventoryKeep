using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryKeepApi.Models
{
    public class Warehouse
    {
        [Key]
        public int WarehouseId { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; } // e.g., "Warehouse A"

        // Foreign Key to Location
        [ForeignKey("Location")]
        public int LocationId { get; set; }
        public Location Location { get; set; }

        // Navigation properties
        public ICollection<Rack> Racks { get; set; } = new List<Rack>();

        // Removed Shelves collection
        // public ICollection<Shelf> Shelves { get; set; } = new List<Shelf>();
    }
}