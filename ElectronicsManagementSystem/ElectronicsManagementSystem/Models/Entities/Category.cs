using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.ComponentModel.DataAnnotations;

namespace ElectronicsManagementSystem.Models.Entities
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        public required string Name { get; set; }

        //One Category -> Many Products
        public List<Product>Products { get; set; }
    }
}
