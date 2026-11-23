using System.ComponentModel.DataAnnotations;

namespace ProductService.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string ProductName { get; set; }

        public int Quantity { get; set; }

        public double Price { get; set; }

        public string Description { get; set; }
    }
}
