using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryKeepApi.Models
{
    public class Location
    {
        [Key]
        public int LocationId { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; }  // e.g., "Durban" or "Johannesburg"

        // Foreign Key to Company
        [ForeignKey("Company")]
        public int CompanyId { get; set; }
        public Company Company { get; set; }

        // Navigation property: a location can have multiple warehouses
        public ICollection<Warehouse> Warehouses { get; set; } = new List<Warehouse>();
    }
}
