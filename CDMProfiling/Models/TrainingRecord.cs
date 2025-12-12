using System.ComponentModel.DataAnnotations;

namespace CDMProfiling.Models
{
    public class TrainingRecord
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Position { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Department { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string TrainorName { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string TrainorPosition { get; set; } = string.Empty;

        [Required]
        public int HoursPerDay { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public string Trainees { get; set; } = string.Empty; // Stored as comma-separated employee IDs

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public string? Notes { get; set; }
    }
}