using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CDMProfiling.Pages.Admin
{
    public class DashboardModel : PageModel
    {
        // Statistics Properties
        public int TotalEmployees { get; set; }
        public int ActiveJobPostings { get; set; }
        public int PendingApplications { get; set; }
        public int OngoingInterviews { get; set; }

        // Department Summary
        public int ComputingStudiesCount { get; set; }
        public int BusinessCount { get; set; }
        public int EducationCount { get; set; }

        public double ComputingStudiesPercentage { get; set; }
        public double BusinessPercentage { get; set; }
        public double EducationPercentage { get; set; }

        public IActionResult OnGet()
        {
            // Check if admin is logged in
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            // Sample data - replace with actual database queries later
            TotalEmployees = 45;
            ActiveJobPostings = 6;
            PendingApplications = 12;
            OngoingInterviews = 5;

            // Department counts
            ComputingStudiesCount = 18;
            BusinessCount = 15;
            EducationCount = 12;

            // Calculate percentages
            if (TotalEmployees > 0)
            {
                ComputingStudiesPercentage = (ComputingStudiesCount * 100.0) / TotalEmployees;
                BusinessPercentage = (BusinessCount * 100.0) / TotalEmployees;
                EducationPercentage = (EducationCount * 100.0) / TotalEmployees;
            }

            return Page();
        }
    }
}