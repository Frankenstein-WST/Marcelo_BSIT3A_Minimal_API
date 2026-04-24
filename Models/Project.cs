using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Marcelo_BSIT3A_API.Models
{
    public class Project
    {
        [Key]
        public int ProjectId { get; set; }

        [Required]
        [MaxLength(200)]
        public string ProjectName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 999999999)]
        public decimal Budget { get; set; }

        public DateTime StartDate { get; set; }

        public bool IsActive { get; set; } = true;

        // Foreign key to Client
        public int ClientId { get; set; }
        public Client? Client { get; set; }
    }
}