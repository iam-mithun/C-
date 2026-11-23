using System.ComponentModel.DataAnnotations;

namespace ElectronicsManagementSystem.Models.DTOs
{
    public class UpdateProductDto
    {
        [Required]
        public required string Name { get; set; }
        [Required]
        public required string Brand { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }

    }
}
