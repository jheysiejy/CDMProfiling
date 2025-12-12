using System.ComponentModel.DataAnnotations;

namespace CDMProfiling.Models
{
    public class PersonalDataSheetData
    {
        public int Id { get; set; }

        public int ApplicationId { get; set; }

        // Personal Information
        [Required]
        [StringLength(100)]
        public string Surname { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? MiddleName { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [StringLength(200)]
        public string PlaceOfBirth { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Sex { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string CivilStatus { get; set; } = string.Empty;

        public decimal? Height { get; set; }

        public decimal? Weight { get; set; }

        [StringLength(10)]
        public string? BloodType { get; set; }

        [Required]
        [StringLength(100)]
        public string Citizenship { get; set; } = string.Empty;

        // Contact Information
        [Required]
        public string ResidentialAddress { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string MobileNumber { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(200)]
        public string EmailAddress { get; set; } = string.Empty;

        // Educational Background
        [StringLength(200)]
        public string? ElementarySchool { get; set; }

        [StringLength(50)]
        public string? ElementaryYear { get; set; }

        [StringLength(200)]
        public string? SecondarySchool { get; set; }

        [StringLength(50)]
        public string? SecondaryYear { get; set; }

        [Required]
        [StringLength(200)]
        public string CollegeSchool { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string CollegeYear { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string CollegeDegree { get; set; } = string.Empty;

        [StringLength(200)]
        public string? GraduateSchool { get; set; }

        [StringLength(50)]
        public string? GraduateYear { get; set; }

        [StringLength(200)]
        public string? GraduateDegree { get; set; }

        // Work Experience & Skills
        public string? WorkExperience { get; set; }

        public string? SpecialSkills { get; set; }

        public string? Certifications { get; set; }

        // References
        [StringLength(200)]
        public string? Reference1Name { get; set; }

        [StringLength(20)]
        public string? Reference1Contact { get; set; }

        [StringLength(200)]
        public string? Reference1Position { get; set; }

        [StringLength(200)]
        public string? Reference2Name { get; set; }

        [StringLength(20)]
        public string? Reference2Contact { get; set; }

        [StringLength(200)]
        public string? Reference2Position { get; set; }

        // Photo
        [StringLength(500)]
        public string? PhotoPath { get; set; }

        public DateTime SubmittedDate { get; set; } = DateTime.Now;

        // Navigation
        public Application? Application { get; set; }
    }
}