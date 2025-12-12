using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CDMProfiling.Models;

namespace CDMProfiling.Pages.Admin
{
    public class TrainingRecordsModel : PageModel
    {
        public List<TrainingRecord> TrainingRecords { get; set; } = new List<TrainingRecord>();
        public List<Employee> AllEmployees { get; set; } = new List<Employee>();

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadTrainingRecords();
            LoadAllEmployees();
            return Page();
        }

        public IActionResult OnPostAdd(string position, string department, string trainorName,
            string trainorPosition, int hoursPerDay, DateTime startDate, DateTime endDate,
            string trainees, string? notes)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadTrainingRecords();

            var newTraining = new TrainingRecord
            {
                Id = TrainingRecords.Count > 0 ? TrainingRecords.Max(t => t.Id) + 1 : 1,
                Position = position,
                Department = department,
                TrainorName = trainorName,
                TrainorPosition = trainorPosition,
                HoursPerDay = hoursPerDay,
                StartDate = startDate,
                EndDate = endDate,
                Trainees = trainees,
                Notes = notes,
                CreatedDate = DateTime.Now
            };

            TrainingRecords.Add(newTraining);
            SaveTrainingRecords();

            TempData["SuccessMessage"] = "Training record added successfully!";
            return RedirectToPage();
        }

        public IActionResult OnPostEdit(int trainingId, string position, string department,
            string trainorName, string trainorPosition, int hoursPerDay, DateTime startDate,
            DateTime endDate, string trainees, string? notes)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadTrainingRecords();

            var training = TrainingRecords.FirstOrDefault(t => t.Id == trainingId);
            if (training != null)
            {
                training.Position = position;
                training.Department = department;
                training.TrainorName = trainorName;
                training.TrainorPosition = trainorPosition;
                training.HoursPerDay = hoursPerDay;
                training.StartDate = startDate;
                training.EndDate = endDate;
                training.Trainees = trainees;
                training.Notes = notes;

                SaveTrainingRecords();
                TempData["SuccessMessage"] = "Training record updated successfully!";
            }

            return RedirectToPage();
        }

        public IActionResult OnPostDelete(int trainingId)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadTrainingRecords();

            var training = TrainingRecords.FirstOrDefault(t => t.Id == trainingId);
            if (training != null)
            {
                TrainingRecords.Remove(training);
                SaveTrainingRecords();
                TempData["SuccessMessage"] = "Training record deleted successfully!";
            }

            return RedirectToPage();
        }

        private void LoadTrainingRecords()
        {
            // Sample data - replace with database
            TrainingRecords = new List<TrainingRecord>
            {
                new TrainingRecord
                {
                    Id = 1,
                    Position = "Web Development Specialist",
                    Department = "Computing Studies",
                    TrainorName = "Dr. Ricardo Santos",
                    TrainorPosition = "Senior Developer",
                    HoursPerDay = 8,
                    StartDate = new DateTime(2024, 11, 1),
                    EndDate = new DateTime(2024, 11, 30),
                    Trainees = "CDM-001, CDM-004",
                    CreatedDate = DateTime.Now.AddDays(-30)
                },
                new TrainingRecord
                {
                    Id = 2,
                    Position = "Business Analytics",
                    Department = "Business",
                    TrainorName = "Prof. Elena Martinez",
                    TrainorPosition = "Data Analyst",
                    HoursPerDay = 6,
                    StartDate = new DateTime(2024, 10, 15),
                    EndDate = new DateTime(2024, 11, 15),
                    Trainees = "CDM-002",
                    CreatedDate = DateTime.Now.AddDays(-45)
                },
                new TrainingRecord
                {
                    Id = 3,
                    Position = "Curriculum Development",
                    Department = "Education",
                    TrainorName = "Dr. Carmen Reyes",
                    TrainorPosition = "Education Specialist",
                    HoursPerDay = 4,
                    StartDate = new DateTime(2024, 9, 1),
                    EndDate = new DateTime(2024, 10, 31),
                    Trainees = "CDM-003",
                    Notes = "Focus on modern teaching methodologies",
                    CreatedDate = DateTime.Now.AddDays(-60)
                }
            };
        }

        private void LoadAllEmployees()
        {
            // Load all employees for certificate generation
            AllEmployees = new List<Employee>
            {
                new Employee
                {
                    Id = 1,
                    EmployeeId = "CDM-001",
                    FullName = "Juan Dela Cruz",
                    Position = "Computer Science Instructor",
                    Department = "Computing Studies"
                },
                new Employee
                {
                    Id = 2,
                    EmployeeId = "CDM-002",
                    FullName = "Maria Santos",
                    Position = "Business Management Professor",
                    Department = "Business"
                },
                new Employee
                {
                    Id = 3,
                    EmployeeId = "CDM-003",
                    FullName = "Pedro Garcia",
                    Position = "Elementary Education Teacher",
                    Department = "Education"
                },
                new Employee
                {
                    Id = 4,
                    EmployeeId = "CDM-004",
                    FullName = "Ana Reyes",
                    Position = "IT Systems Administrator",
                    Department = "Computing Studies"
                }
            };
        }

        private void SaveTrainingRecords()
        {
            // Save to database in production
        }
    }
}