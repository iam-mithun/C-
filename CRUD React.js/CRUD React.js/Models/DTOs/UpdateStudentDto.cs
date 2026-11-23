namespace CRUD_React.js.Models.DTOs
{
    public class UpdateStudentDto
    {
        public required string Name { get; set; }
        public required string Email { get; set; }
        public string? Phone { get; set; }
        public string? Department { get; set; }
    }
}
