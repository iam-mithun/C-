using Microsoft.Identity.Client;

namespace CRUD_api.Models
{
    public class AddStudentDto
    {
        public required string Name { get; set; }

        public required string Email { get; set; }
        public string Phone { get; set; }

        public decimal Salary { get; set; }
    }
}
