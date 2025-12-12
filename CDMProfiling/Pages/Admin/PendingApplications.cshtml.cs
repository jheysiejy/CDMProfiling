using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CDMProfiling.Models;

namespace CDMProfiling.Pages.Admin
{
    public class PendingApplicationsModel : PageModel
    {
        public List<Application> Applications { get; set; } = new List<Application>();

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadApplications();
            return Page();
        }

        public IActionResult OnPostEdit(int applicationId, string fullName, string email,
            string phoneNumber, string messengerLink, string? notes)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadApplications();

            var application = Applications.FirstOrDefault(a => a.Id == applicationId);
            if (application != null)
            {
                application.FullName = fullName;
                application.Email = email;
                application.PhoneNumber = phoneNumber;
                application.MessengerLink = messengerLink;
                application.Notes = notes;

                SaveApplications();
                TempData["SuccessMessage"] = "Application updated successfully!";
            }

            return RedirectToPage();
        }

        public IActionResult OnPostDelete(int applicationId)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadApplications();

            var application = Applications.FirstOrDefault(a => a.Id == applicationId);
            if (application != null)
            {
                Applications.Remove(application);
                SaveApplications();
                TempData["SuccessMessage"] = "Application deleted successfully!";
            }

            return RedirectToPage();
        }

        public IActionResult OnPostInviteInterview(int applicationId, DateTime interviewDate,
            string interviewTime, string interviewLocation, string? interviewNotes)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadApplications();

            var application = Applications.FirstOrDefault(a => a.Id == applicationId);
            if (application != null)
            {
                application.Status = "Invited for Interview";

                // Combine date and time
                var timeParts = interviewTime.Split(':');
                var fullInterviewDateTime = interviewDate
                    .AddHours(int.Parse(timeParts[0]))
                    .AddMinutes(int.Parse(timeParts[1]));

                // In production:
                // 1. Send email to applicant with interview details
                // 2. Send messenger message with Personal Data Sheet form link
                // 3. Create interview record in database

                SaveApplications();

                TempData["SuccessMessage"] = $"Interview invitation sent to {application.FullName}! " +
                    $"Email sent to {application.Email} and PDS form link sent via Messenger.";
            }

            return RedirectToPage();
        }

        private void LoadApplications()
        {
            // Sample data - replace with database
            Applications = new List<Application>
            {
                new Application
                {
                    Id = 1,
                    JobPositionId = 1,
                    FullName = "Carlos Mendoza",
                    Email = "carlos.mendoza@email.com",
                    PhoneNumber = "09123456789",
                    MessengerLink = "https://m.me/carlosmendoza",
                    ResumePath = "/uploads/resume_carlos.pdf",
                    ApplicationDate = DateTime.Now.AddDays(-5),
                    Status = "Pending",
                    JobPosition = new JobPosition
                    {
                        Id = 1,
                        Title = "Computer Science Instructor",
                        Department = "Computing Studies"
                    }
                },
                new Application
                {
                    Id = 2,
                    JobPositionId = 2,
                    FullName = "Sofia Rodriguez",
                    Email = "sofia.rodriguez@email.com",
                    PhoneNumber = "09187654321",
                    MessengerLink = "https://m.me/sofiarodriguez",
                    ResumePath = "/uploads/resume_sofia.pdf",
                    ApplicationDate = DateTime.Now.AddDays(-3),
                    Status = "Pending",
                    JobPosition = new JobPosition
                    {
                        Id = 2,
                        Title = "Business Management Professor",
                        Department = "Business"
                    }
                },
                new Application
                {
                    Id = 3,
                    JobPositionId = 1,
                    FullName = "Miguel Santos",
                    Email = "miguel.santos@email.com",
                    PhoneNumber = "09171234567",
                    MessengerLink = "https://m.me/miguelsantos",
                    ResumePath = "/uploads/resume_miguel.pdf",
                    ApplicationDate = DateTime.Now.AddDays(-7),
                    Status = "Pending",
                    JobPosition = new JobPosition
                    {
                        Id = 1,
                        Title = "Computer Science Instructor",
                        Department = "Computing Studies"
                    }
                }
            };
        }

        private void SaveApplications()
        {
            // Save to database in production
        }
    }
}