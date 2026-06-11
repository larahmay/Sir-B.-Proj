namespace ProductManagementSystem.Features.Data.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int CategoryId { get; set; }

        public int BrandId { get; set; }

        // 🔥 NEW
        public int SupplierId { get; set; }

        public int Stock { get; set; }

        // NAVIGATION
        public Category? Category { get; set; }

        public Brand? Brand { get; set; }

        // 🔥 NEW
        public Supplier? Supplier { get; set; }
    }
}