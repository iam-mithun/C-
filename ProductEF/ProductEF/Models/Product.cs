using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductEF.Models
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("student_Id")]
        public int ProductId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }

    }
}
