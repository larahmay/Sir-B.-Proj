using System.Collections.Generic;

namespace ProductManagementSystem.Features.Data.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public List<Product> Products { get; set; } = new();
    }
}