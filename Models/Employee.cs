using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Marcelo_BSIT3A_API.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Range(0, 10000000)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }

        // Foreign key to Department
        public int DepartmentId { get; set; }

        // Navigation property
        public Department? Department { get; set; }
    }
}