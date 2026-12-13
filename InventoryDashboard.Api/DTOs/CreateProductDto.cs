using System.ComponentModel.DataAnnotations;

namespace InventoryDashboard.Api.DTOs
{
    // Inbound (POST /api/products): Validates new SKU creation
    public class CreateProductDto
    {
        [Required]
        [MaxLength(30)]
        public string SKU { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }


        [Range(0.01, 9999999999999999.99, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative.")]
        public int StockQuantity { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Reorder level cannot be negative.")]
        public int ReorderLevel { get; set; }
    }
}
