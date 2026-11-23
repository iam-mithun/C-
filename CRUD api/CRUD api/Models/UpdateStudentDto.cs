using Microsoft.Identity.Client;

namespace CRUD_api.Models
{
    public class UpdateStudentDto
    {
        public required string Name { get; set; }

        public required string Email { get; set; }

        public string? Phone { get; set; }

        public double Salary { get; set; }
    }
}
