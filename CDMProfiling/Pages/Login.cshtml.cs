using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CDMProfiling.Pages
{
    public class LoginModel : PageModel
    {
        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
            // Check if already logged in
            if (HttpContext.Session.GetString("IsAdminLoggedIn") == "true")
            {
                Response.Redirect("/Admin/Dashboard");
            }
        }

        public IActionResult OnPost(string username, string password)
        {
            // Validate credentials
            if (username == "cdm_hradmin" && password == "cdm2025")
            {
                // Set session
                HttpContext.Session.SetString("IsAdminLoggedIn", "true");
                HttpContext.Session.SetString("AdminUsername", username);

                // Redirect to admin dashboard
                return RedirectToPage("/Admin/Dashboard");
            }
            else
            {
                ErrorMessage = "Invalid username or password. Please try again.";
                return Page();
            }
        }
    }
}