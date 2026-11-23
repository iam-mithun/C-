namespace CRUD_api.Models.Entities
{
    public class Student
    {
        public Guid Id { get; set; }

        public required string Name { get; set; }

        public required string Email { get; set; }

        public string? Phone { get; set; }

        public decimal Salary { get; set; }


    }
}
