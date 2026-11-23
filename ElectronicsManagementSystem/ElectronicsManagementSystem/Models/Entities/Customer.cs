using System.ComponentModel.DataAnnotations;

namespace ElectronicsManagementSystem.Models.Entities
{
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        public required string Name { get; set; }
        [Required]
        public required string Email { get; set; }

        public string? Phone { get; set; }

        public List<Order> Orders { get; set; }


    }
}
