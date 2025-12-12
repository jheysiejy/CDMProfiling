using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CDMProfiling.Models;

namespace CDMProfiling.Pages.Admin
{
    public class GenerateCertificateModel : PageModel
    {
        public List<Employee> ActiveEmployees { get; set; } = new List<Employee>();

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadActiveEmployees();
            return Page();
        }

        private void LoadActiveEmployees()
        {
            // Load only active employees - replace with database query
            ActiveEmployees = new List<Employee>
            {
                new Employee
                {
                    Id = 1,
                    EmployeeId = "CDM-001",
                    FullName = "Juan Dela Cruz",
                    Position = "Computer Science Instructor",
                    Department = "Computing Studies",
                    StartDate = new DateTime(2020, 1, 15),
                    Status = "Active"
                },
                new Employee
                {
                    Id = 2,
                    EmployeeId = "CDM-002",
                    FullName = "Maria Santos",
                    Position = "Business Management Professor",
                    Department = "Business",
                    StartDate = new DateTime(2019, 6, 1),
                    Status = "Active"
                },
                new Employee
                {
                    Id = 3,
                    EmployeeId = "CDM-003",
                    FullName = "Pedro Garcia",
                    Position = "Elementary Education Teacher",
                    Department = "Education",
                    StartDate = new DateTime(2018, 3, 10),
                    Status = "Active"
                },
                new Employee
                {
                    Id = 4,
                    EmployeeId = "CDM-004",
                    FullName = "Ana Reyes",
                    Position = "IT Systems Administrator",
                    Department = "Computing Studies",
                    StartDate = new DateTime(2021, 8, 20),
                    Status = "Active"
                }
            };
        }
    }
}