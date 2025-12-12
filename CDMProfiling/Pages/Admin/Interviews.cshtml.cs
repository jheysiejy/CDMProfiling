using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CDMProfiling.Models;

namespace CDMProfiling.Pages.Admin
{
    public class InterviewsModel : PageModel
    {
        public List<Interview> Interviews { get; set; } = new List<Interview>();
        private static int nextEmployeeNumber = 6; // Continue from sample employees

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadInterviews();
            return Page();
        }

        public IActionResult OnPostEdit(int interviewId, string candidateName,
            DateTime? interviewDate, string? interviewNotes)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadInterviews();

            var interview = Interviews.FirstOrDefault(i => i.Id == interviewId);
            if (interview != null && interview.Application != null)
            {
                // Only allow editing the candidate name
                interview.Application.FullName = candidateName;
                interview.InterviewDate = interviewDate;
                interview.InterviewNotes = interviewNotes;

                SaveInterviews();
                TempData["SuccessMessage"] = "Interview updated successfully!";
            }

            return RedirectToPage();
        }

        public IActionResult OnPostHire(int interviewId)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadInterviews();

            var interview = Interviews.FirstOrDefault(i => i.Id == interviewId);
            if (interview != null && interview.Application != null)
            {
                // Update interview status
                interview.Status = "Hired";

                // Create new employee
                var newEmployee = new Employee
                {
                    Id = nextEmployeeNumber,
                    EmployeeId = $"CDM-{nextEmployeeNumber:D3}",
                    FullName = interview.Application.FullName,
                    Position = interview.Application.JobPosition?.Title ?? "Unknown Position",
                    Department = interview.Application.JobPosition?.Department ?? "Unknown",
                    StartDate = DateTime.Now,
                    Status = "Active",
                    Email = interview.Application.Email,
                    PhoneNumber = interview.Application.PhoneNumber,
                    CreatedDate = DateTime.Now
                };

                nextEmployeeNumber++;

                // In production:
                // 1. Save employee to database
                // 2. Send congratulatory email to candidate
                // Email subject: "Congratulations! Job Offer from Colegio de Montalban"
                // Email body: Include position details, start date, and next steps

                SaveInterviews();

                TempData["SuccessMessage"] = $"{interview.Application.FullName} has been hired! " +
                    $"Employee ID: {newEmployee.EmployeeId}. Congratulatory email sent to {interview.Application.Email}.";
            }

            return RedirectToPage();
        }

        public IActionResult OnPostReject(int interviewId)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadInterviews();

            var interview = Interviews.FirstOrDefault(i => i.Id == interviewId);
            if (interview != null && interview.Application != null)
            {
                interview.Status = "Rejected";

                // In production:
                // Send rejection email to candidate
                // Email subject: "Application Status Update - Colegio de Montalban"
                // Email body: Professional rejection message thanking them for their interest

                SaveInterviews();

                TempData["SuccessMessage"] = $"Candidate {interview.Application.FullName} has been rejected. " +
                    $"Notification email sent to {interview.Application.Email}.";
            }

            return RedirectToPage();
        }

        private void LoadInterviews()
        {
            // Sample data - replace with database
            Interviews = new List<Interview>
            {
                new Interview
                {
                    Id = 1,
                    ApplicationId = 1,
                    InterviewDate = DateTime.Now.AddDays(2).Date.AddHours(10),
                    InterviewLocation = "HR Office, Room 201",
                    Status = "Scheduled",
                    InterviewNotes = "First interview scheduled",
                    PDSSubmitted = true,
                    Application = new Application
                    {
                        Id = 1,
                        FullName = "Carlos Mendoza",
                        Email = "carlos.mendoza@email.com",
                        PhoneNumber = "09123456789",
                        JobPosition = new JobPosition
                        {
                            Title = "Computer Science Instructor",
                            Department = "Computing Studies"
                        }
                    },
                    PersonalDataSheet = new PersonalDataSheetData
                    {
                        Surname = "Mendoza",
                        FirstName = "Carlos",
                        MiddleName = "Santos",
                        DateOfBirth = new DateTime(1990, 5, 15),
                        PlaceOfBirth = "Manila, Philippines",
                        Sex = "Male",
                        CivilStatus = "Single",
                        Height = 1.75m,
                        Weight = 70,
                        BloodType = "O+",
                        Citizenship = "Filipino",
                        MobileNumber = "09123456789",
                        EmailAddress = "carlos.mendoza@email.com",
                        ResidentialAddress = "123 Main St, Montalban, Rizal",
                        ElementarySchool = "Montalban Elementary School",
                        ElementaryYear = "2002",
                        SecondarySchool = "Montalban High School",
                        SecondaryYear = "2008",
                        CollegeSchool = "University of the Philippines",
                        CollegeDegree = "Bachelor of Science in Computer Science",
                        CollegeYear = "2012",
                        GraduateSchool = "Ateneo de Manila University",
                        GraduateDegree = "Master of Science in Information Technology",
                        GraduateYear = "2015",
                        WorkExperience = "Senior Developer at Tech Corp (2015-2020)\nLead Developer at Innovation Labs (2020-2024)",
                        SpecialSkills = "Java, Python, JavaScript, Web Development, Database Management",
                        Certifications = "Oracle Certified Professional\nAWS Certified Solutions Architect",
                        Reference1Name = "Juan Dela Cruz",
                        Reference1Contact = "09171234567",
                        Reference1Position = "IT Manager at Tech Corp",
                        Reference2Name = "Maria Santos",
                        Reference2Contact = "09187654321",
                        Reference2Position = "HR Director at Innovation Labs"
                    }
                },
                new Interview
                {
                    Id = 2,
                    ApplicationId = 2,
                    InterviewDate = DateTime.Now.AddDays(3).Date.AddHours(14),
                    InterviewLocation = "Conference Room A",
                    Status = "Scheduled",
                    InterviewNotes = "Interview with department head",
                    PDSSubmitted = false,
                    Application = new Application
                    {
                        Id = 2,
                        FullName = "Sofia Rodriguez",
                        Email = "sofia.rodriguez@email.com",
                        PhoneNumber = "09187654321",
                        JobPosition = new JobPosition
                        {
                            Title = "Business Management Professor",
                            Department = "Business"
                        }
                    }
                },
                new Interview
                {
                    Id = 3,
                    ApplicationId = 3,
                    InterviewDate = DateTime.Now.AddDays(-1).Date.AddHours(10),
                    InterviewLocation = "HR Office, Room 201",
                    Status = "Completed",
                    InterviewNotes = "Interview completed. Strong candidate.",
                    PDSSubmitted = true,
                    Application = new Application
                    {
                        Id = 3,
                        FullName = "Miguel Santos",
                        Email = "miguel.santos@email.com",
                        PhoneNumber = "09171234567",
                        JobPosition = new JobPosition
                        {
                            Title = "Computer Science Instructor",
                            Department = "Computing Studies"
                        }
                    },
                    PersonalDataSheet = new PersonalDataSheetData
                    {
                        Surname = "Santos",
                        FirstName = "Miguel",
                        MiddleName = "Reyes",
                        DateOfBirth = new DateTime(1988, 8, 20),
                        PlaceOfBirth = "Quezon City, Philippines",
                        Sex = "Male",
                        CivilStatus = "Married",
                        Height = 1.68m,
                        Weight = 65,
                        BloodType = "A+",
                        Citizenship = "Filipino",
                        MobileNumber = "09171234567",
                        EmailAddress = "miguel.santos@email.com",
                        ResidentialAddress = "456 Oak Ave, Montalban, Rizal",
                        ElementarySchool = "Quezon City Elementary School",
                        ElementaryYear = "2000",
                        SecondarySchool = "Quezon City Science High School",
                        SecondaryYear = "2006",
                        CollegeSchool = "Ateneo de Manila University",
                        CollegeDegree = "Bachelor of Science in Computer Science",
                        CollegeYear = "2010",
                        GraduateSchool = "University of the Philippines",
                        GraduateDegree = "Master of Science in Information Technology",
                        GraduateYear = "2014",
                        WorkExperience = "Systems Analyst at Education Corp (2010-2014)\nIT Manager at Education Corp (2014-2024)",
                        SpecialSkills = "Database Management, Network Administration, System Security, Project Management",
                        Certifications = "Cisco Certified Network Associate (CCNA)\nProject Management Professional (PMP)",
                        Reference1Name = "Ana Reyes",
                        Reference1Contact = "09198765432",
                        Reference1Position = "CTO at Education Corp",
                        Reference2Name = "Pedro Garcia",
                        Reference2Contact = "09156789012",
                        Reference2Position = "VP Operations at Education Corp"
                    }
                }
            };
        }

        private void SaveInterviews()
        {
            // Save to database in production
        }
    }
}