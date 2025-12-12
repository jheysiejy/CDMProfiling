using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CDMProfiling.Models;

namespace CDMProfiling.Pages.Admin
{
    public class EmployeesModel : PageModel
    {
        public List<Employee> Employees { get; set; } = new List<Employee>();
        private static int nextEmployeeNumber = 1;

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadEmployees();
            return Page();
        }

        public IActionResult OnPostAdd(string fullName, string position, string department,
            DateTime startDate, string? email, string? phoneNumber, string? address)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadEmployees();

            var newEmployee = new Employee
            {
                Id = Employees.Count > 0 ? Employees.Max(e => e.Id) + 1 : 1,
                EmployeeId = $"CDM-{nextEmployeeNumber:D3}",
                FullName = fullName,
                Position = position,
                Department = department,
                StartDate = startDate,
                Status = "Active",
                Email = email,
                PhoneNumber = phoneNumber,
                Address = address,
                CreatedDate = DateTime.Now
            };

            Employees.Add(newEmployee);
            nextEmployeeNumber++;

            // Store in session (temporary - replace with database later)
            SaveEmployees();

            TempData["SuccessMessage"] = "Employee added successfully!";
            return RedirectToPage();
        }

        public IActionResult OnPostEdit(int employeeId, string fullName, string position,
            string department, string status, string? email, string? phoneNumber)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadEmployees();

            var employee = Employees.FirstOrDefault(e => e.Id == employeeId);
            if (employee != null)
            {
                employee.FullName = fullName;
                employee.Position = position;
                employee.Department = department;
                employee.Status = status;
                employee.Email = email;
                employee.PhoneNumber = phoneNumber;

                if (status != "Active" && employee.EndDate == null)
                {
                    employee.EndDate = DateTime.Now;
                }

                SaveEmployees();
                TempData["SuccessMessage"] = "Employee updated successfully!";
            }

            return RedirectToPage();
        }

        public IActionResult OnPostDelete(int employeeId)
        {
            if (HttpContext.Session.GetString("IsAdminLoggedIn") != "true")
            {
                return RedirectToPage("/Login");
            }

            LoadEmployees();

            var employee = Employees.FirstOrDefault(e => e.Id == employeeId);
            if (employee != null)
            {
                Employees.Remove(employee);
                SaveEmployees();
                TempData["SuccessMessage"] = "Employee deleted successfully!";
            }

            return RedirectToPage();
        }

        private void LoadEmployees()
        {
            // Sample data - replace with database later
            if (Employees.Count == 0)
            {
                Employees = new List<Employee>
                {
                    new Employee
                    {
                        Id = 1,
                        EmployeeId = "CDM-001",
                        FullName = "Juan Dela Cruz",
                        Position = "Computer Science Instructor",
                        Department = "Computing Studies",
                        StartDate = new DateTime(2020, 1, 15),
                        Status = "Active",
                        Email = "juan.delacruz@cdm.edu.ph",
                        PhoneNumber = "09123456789"
                    },
                    new Employee
                    {
                        Id = 2,
                        EmployeeId = "CDM-002",
                        FullName = "Maria Santos",
                        Position = "Business Management Professor",
                        Department = "Business",
                        StartDate = new DateTime(2019, 6, 1),
                        Status = "Active",
                        Email = "maria.santos@cdm.edu.ph",
                        PhoneNumber = "09187654321"
                    },
                    new Employee
                    {
                        Id = 3,
                        EmployeeId = "CDM-003",
                        FullName = "Pedro Garcia",
                        Position = "Elementary Education Teacher",
                        Department = "Education",
                        StartDate = new DateTime(2018, 3, 10),
                        Status = "Active",
                        Email = "pedro.garcia@cdm.edu.ph",
                        PhoneNumber = "09171234567"
                    },
                    new Employee
                    {
                        Id = 4,
                        EmployeeId = "CDM-004",
                        FullName = "Ana Reyes",
                        Position = "IT Systems Administrator",
                        Department = "Computing Studies",
                        StartDate = new DateTime(2021, 8, 20),
                        Status = "Active",
                        Email = "ana.reyes@cdm.edu.ph",
                        PhoneNumber = "09198765432"
                    },
                    new Employee
                    {
                        Id = 5,
                        EmployeeId = "CDM-005",
                        FullName = "Roberto Fernandez",
                        Position = "Marketing Coordinator",
                        Department = "Business",
                        StartDate = new DateTime(2017, 11, 5),
                        Status = "Resigned",
                        EndDate = new DateTime(2024, 10, 31),
                        Email = "roberto.fernandez@cdm.edu.ph",
                        PhoneNumber = "09156789012"
                    }
                };
                nextEmployeeNumber = 6;
            }
        }

        private void SaveEmployees()
        {
            // In a real application, save to database
            // For now, this is just a placeholder
        }
    }
}