using System.ComponentModel.DataAnnotations;

namespace ProductManagementSystem.Features.Data.Models
{
    public class Supplier
    {
        public int Id { get; set; }

        [Required]
        public string SupplierName { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string Contact { get; set; } = string.Empty;

        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;
    }
}