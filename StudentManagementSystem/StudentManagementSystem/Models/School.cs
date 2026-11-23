using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Models
{
    public class School
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int SchoolId { get; set; }

        [Required]
        public string Name { get; set; }

        public string Board { get; set; }

        public string Address { get; set; }


    }
}
