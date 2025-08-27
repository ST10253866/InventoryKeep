using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryKeep.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [ForeignKey("Company")]
        public int CompanyId { get; set; }

         [Required, MaxLength(200)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required, MaxLength(50)]
        public string Role { get; set; }

        // Navigation property
        public Company Company { get; set; }
    }
}