using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;  // ← Make sure this is here
namespace InventoryKeepApi.Models
{
    public class Company
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // ← Important!
        public int CompanyId { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; }

        // Relationships
        
        public ICollection<Location> Locations { get; set; } = new List<Location>();
        public ICollection<Product> Products { get; set; } = new List<Product>();
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}