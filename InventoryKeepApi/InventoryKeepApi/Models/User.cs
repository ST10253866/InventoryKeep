using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryKeepApi.Models
{
    
    public class User
    {
        [Key]
        public int UserId { get; set; }

        // Company association
        [ForeignKey("Company")]
        public int CompanyId { get; set; }
        public Company Company { get; set; }

        // Optional: restrict user to a specific location
        [ForeignKey("Location")]
        public int? LocationId { get; set; }
        public Location? Location { get; set; }

        [Required, MaxLength(200)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required, MaxLength(50)]
        public string Role { get; set; }
    }
}
