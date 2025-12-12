using System.ComponentModel.DataAnnotations;

namespace CDMProfiling.Models
{
    public class Interview
    {
        public int Id { get; set; }

        [Required]
        public int ApplicationId { get; set; }

        public DateTime? InterviewDate { get; set; }

        [StringLength(500)]
        public string? InterviewNotes { get; set; }

        [StringLength(200)]
        public string? InterviewLocation { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Scheduled"; // Scheduled, Completed, Hired, Rejected

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool PDSSubmitted { get; set; } = false;

        // Navigation property
        public virtual Application? Application { get; set; }
        public virtual PersonalDataSheetData? PersonalDataSheet { get; set; }
    }
}