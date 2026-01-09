using System.ComponentModel.DataAnnotations;
using System.Collections.Generic; // <-- This is the important line

namespace EmployeeManagement.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // This links the Department back to the Employees
        public List<Employee>? Employees { get; set; }
    }
}