using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectronicsManagementSystem.Models.Entities
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public required string Name { get; set; }
        [Required]
        public required string Brand { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }

        // Foreign Key
        public int CategoryId { get; set; }

        // Navigation Property
        public Category Category { get; set; }

        // One Product has Many Orders.
        public List<OrderItem> OrderItems { get; set; }
    }
}
