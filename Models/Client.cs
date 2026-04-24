using System.ComponentModel.DataAnnotations;

namespace Marcelo_BSIT3A_API.Models
{
    public class Client
    {
        [Key]
        public int ClientId { get; set; }

        [Required]
        [MaxLength(200)]
        public string CompanyName { get; set; } = string.Empty;

        [EmailAddress]
        public string ContactEmail { get; set; } = string.Empty;

        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        // Navigation property
        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}