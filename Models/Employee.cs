using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagement.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string Name { get; set; } = "";

        [Column(TypeName = "decimal(18, 2)")]
        [Range(0, 10_00_00_000)]
        public decimal Salary { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Phone]
        public string? Phone { get; set; }

        public DateTime? DateJoined { get; set; }

        // --- THIS IS THE UPDATED SECTION ---

        [Display(Name = "Department")]
        [Required(ErrorMessage = "Please select a department.")] // <-- ADDED THIS
        [Range(1, int.MaxValue, ErrorMessage = "Please select a department.")] // <-- ADDED THIS
        public int DepartmentId { get; set; } // The foreign key

        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; } // The navigation property
    }
}