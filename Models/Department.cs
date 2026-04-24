using System.ComponentModel.DataAnnotations;

namespace Marcelo_BSIT3A_API.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        // Navigation property (one dept → many employees)
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}