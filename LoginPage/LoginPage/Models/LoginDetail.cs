

using System.ComponentModel.DataAnnotations;

namespace LoginPage.Models
{
    public class LoginDetail
    {
        [Key]
        public int Id { get; set; }
        public string Email{ get; set; }
        public string Password { get; set; }
        public string Type { get; set; }
    }
}
