namespace CRUD_React.js.Models.DTOs
{
    public class AddStudentDto
    {
        public required string Name { get; set; }
        public required string Email { get; set; }

        public string? Phone { get; set; }
        public string? Department { get; set; }
    }
}
