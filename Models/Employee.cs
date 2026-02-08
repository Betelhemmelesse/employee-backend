// Models/Employee.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EmployeeApi.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public decimal Salary { get; set; }

        // --- HIERARCHY LOGIC ---
        // This is the ID of the boss
        public int? ManagerId { get; set; }

        // This allows us to access the Boss's details
        [ForeignKey("ManagerId")]
        [JsonIgnore] // Prevents "Cycle" errors
        public Employee? Manager { get; set; }

        // This allows us to see who reports to this person
        [JsonIgnore] 
        public ICollection<Employee> Subordinates { get; set; } = new List<Employee>();
    }
}