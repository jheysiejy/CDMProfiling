using System.ComponentModel.DataAnnotations;

namespace CDMProfiling.Models
{
    public class Application
    {
        public int Id { get; set; }

        [Required]
        public int JobPositionId { get; set; }

        [Required]
        [StringLength(200)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [Url]
        [StringLength(300)]
        public string MessengerLink { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string ResumePath { get; set; } = string.Empty;

        public DateTime ApplicationDate { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Invited for Interview, Hired, Rejected

        public string? Notes { get; set; }

        // Navigation properties - These will be loaded by Entity Framework if using database
        public JobPosition? JobPosition { get; set; }
        public Interview? Interview { get; set; }
    }
}