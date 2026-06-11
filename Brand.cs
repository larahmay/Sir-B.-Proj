using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductManagementSystem.Features.Data.Models
{
    public class Brand
    {
        public int Id { get; set; }

        [Required]
        public string BrandName { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = "Active";

        // 🔥 RELATIONSHIP
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }
    }
}