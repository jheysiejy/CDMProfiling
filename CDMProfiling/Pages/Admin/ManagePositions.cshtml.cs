using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CDMProfiling.Models;

namespace CDMProfiling.Pages.Admin
{
    public class ManagePositionsModel : PageModel
    {
        public List<JobPosition> JobPositions { get; set; } = new List<JobPosition>();

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadPositions();
            return Page();
        }

        public IActionResult OnPostAdd(string title, string department, string employmentType,
            string description, string requirements)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadPositions();

            var newPosition = new JobPosition
            {
                Id = JobPositions.Count > 0 ? JobPositions.Max(p => p.Id) + 1 : 1,
                Title = title,
                Department = department,
                Status = "Open", // Automatically set to Open
                EmploymentType = employmentType,
                Description = description,
                Requirements = requirements,
                DatePosted = DateTime.Now
            };

            JobPositions.Add(newPosition);
            SavePositions();

            TempData["SuccessMessage"] = "Job position posted successfully!";
            return RedirectToPage();
        }

        public IActionResult OnPostEdit(int positionId, string title, string department,
            string employmentType, string status, string description, string requirements)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadPositions();

            var position = JobPositions.FirstOrDefault(p => p.Id == positionId);
            if (position != null)
            {
                position.Title = title;
                position.Department = department;
                position.EmploymentType = employmentType;
                position.Status = status;
                position.Description = description;
                position.Requirements = requirements;

                if (status == "Closed" && position.DateClosed == null)
                {
                    position.DateClosed = DateTime.Now;
                }

                SavePositions();
                TempData["SuccessMessage"] = "Job position updated successfully!";
            }

            return RedirectToPage();
        }

        public IActionResult OnPostDelete(int positionId)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadPositions();

            var position = JobPositions.FirstOrDefault(p => p.Id == positionId);
            if (position != null)
            {
                JobPositions.Remove(position);
                SavePositions();
                TempData["SuccessMessage"] = "Job position deleted successfully!";
            }

            return RedirectToPage();
        }

        private void LoadPositions()
        {
            // Load from Index page's data for now
            // In production, this would come from a database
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
                    Requirements = "Master's degree in Computer Science, 2+ years teaching experience, proficiency in multiple programming languages.",
                    DatePosted = DateTime.Now.AddDays(-15)
                },
                new JobPosition
                {
                    Id = 2,
                    Title = "Business Management Professor",
                    Department = "Business",
                    Status = "Open",
                    EmploymentType = "Full-time",
                    Description = "Deliver lectures on business management principles and supervise student research.",
                    Requirements = "PhD in Business Administration, 5+ years industry experience, published research papers.",
                    DatePosted = DateTime.Now.AddDays(-10)
                },
                new JobPosition
                {
                    Id = 3,
                    Title = "Elementary Education Teacher",
                    Department = "Education",
                    Status = "Closed",
                    EmploymentType = "Part-time",
                    Description = "Develop and implement curriculum for elementary education students.",
                    Requirements = "Bachelor's degree in Education, valid teaching license, 3+ years classroom experience.",
                    DatePosted = DateTime.Now.AddDays(-30),
                    DateClosed = DateTime.Now.AddDays(-5)
                }
            };
        }

        private void SavePositions()
        {
            // Save to database in production
        }
    }
}