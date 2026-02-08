// DTOs/EmployeeDto.cs
namespace EmployeeApi.DTOs
{
    // What the user sends to create/update
    public class CreateEmployeeDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }
        public int? ManagerId { get; set; }
    }

    // What we send back to the user (frontend)
    public class GetEmployeeDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }
        public int? ManagerId { get; set; }
        public string ManagerName { get; set; } // Extra helper field
    }
}