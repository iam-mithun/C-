using System.ComponentModel.DataAnnotations;

namespace Learning2.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string? ProductName { get; set; }
        public string? Category { get; set; }
    }
}
