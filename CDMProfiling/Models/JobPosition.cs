using System.ComponentModel.DataAnnotations;

namespace CDMProfiling.Models
{
    public class JobPosition
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Department { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Open"; // Open or Closed

        [StringLength(50)]
        public string? EmploymentType { get; set; } = "Full-time"; // Full-time, Part-time, Contract

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Requirements { get; set; } = string.Empty;

        public DateTime DatePosted { get; set; } = DateTime.Now;

        public DateTime? DateClosed { get; set; }

        // Navigation property - Will be loaded by Entity Framework if using database
        public ICollection<Application>? Applications { get; set; }
    }
}