using Microsoft.AspNetCore.Mvc.RazorPages;
using CDMProfiling.Models;

namespace CDMProfiling.Pages
{
    public class IndexModel : PageModel
    {
        public List<JobPosition> JobPositions { get; set; } = new List<JobPosition>();

        public void OnGet()
        {
            // Sample data - replace with database call later
            JobPositions = new List<JobPosition>
            {
                new JobPosition
                {
                    Id = 1,
                    Title = "Computer Science Instructor",
                    Department = "Computing Studies",
                    Status = "Open",
                    EmploymentType = "Full-time",
                    Description = "Teach programming courses and guide students in software development projects.",
                    Requirements = "Master's degree in Computer Science, 2+ years teaching experience, proficiency in multiple programming languages."
                },
                new JobPosition
                {
                    Id = 2,
                    Title = "Business Management Professor",
                    Department = "Business",
                    Status = "Open",
                    EmploymentType = "Full-time",
                    Description = "Deliver lectures on business management principles and supervise student research.",
                    Requirements = "PhD in Business Administration, 5+ years industry experience, published research papers."
                },
                new JobPosition
                {
                    Id = 3,
                    Title = "Elementary Education Teacher",
                    Department = "Education",
                    Status = "Closed",
                    EmploymentType = "Part-time",
                    Description = "Develop and implement curriculum for elementary education students.",
                    Requirements = "Bachelor's degree in Education, valid teaching license, 3+ years classroom experience."
                },
                new JobPosition
                {
                    Id = 4,
                    Title = "IT Systems Administrator",
                    Department = "Computing Studies",
                    Status = "Open",
                    EmploymentType = "Full-time",
                    Description = "Manage and maintain campus IT infrastructure and provide technical support.",
                    Requirements = "Bachelor's degree in IT, network certifications, experience with server administration."
                },
                new JobPosition
                {
                    Id = 5,
                    Title = "Marketing Coordinator",
                    Department = "Business",
                    Status = "Open",
                    EmploymentType = "Contract",
                    Description = "Develop marketing strategies and manage promotional campaigns for the institution.",
                    Requirements = "Degree in Marketing, digital marketing experience, strong communication skills."
                },
                new JobPosition
                {
                    Id = 6,
                    Title = "Special Education Teacher",
                    Department = "Education",
                    Status = "Open",
                    EmploymentType = "Part-time",
                    Description = "Provide specialized instruction for students with diverse learning needs.",
                    Requirements = "Special Education certification, experience with IEP development, patience and empathy."
                }
            };
        }

        public void OnPost()
        {
            // Handle application submission
            // Will implement later with database
        }
    }
}