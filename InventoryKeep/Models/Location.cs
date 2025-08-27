using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryKeep.Models
{
    public class Location
    {
        [Key]
        public int LocationId { get; set; }

        public string Warehouse { get; set; }

        [MaxLength(200)]
        public string? Shelf { get; set; }

        
        [MaxLength(200)]
        public string? Rack { get; set; }

        // Foreign Key
        [ForeignKey("Company")]
        public int CompanyId { get; set; }
        public Company Company { get; set; }

        // Relationships
        public ICollection<Inventory> Inventory { get; set; }
    }
}
