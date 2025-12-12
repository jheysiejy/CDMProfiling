using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CDMProfiling.Pages
{
    public class PersonalDataSheetModel : PageModel
    {
        public int ApplicationId { get; set; }
        public bool SubmissionSuccess { get; set; }
        public string? ErrorMessage { get; set; }

        public void OnGet(int? id)
        {
            if (id.HasValue)
            {
                ApplicationId = id.Value;
            }
            else
            {
                ErrorMessage = "Invalid application link. Please use the link sent to your messenger.";
            }
        }

        public IActionResult OnPost()
        {
            try
            {
                // Collect all form data
                var applicationId = int.Parse(Request.Form["applicationId"]);

                // Personal Information
                var surname = Request.Form["surname"].ToString();
                var firstName = Request.Form["firstName"].ToString();
                var middleName = Request.Form["middleName"].ToString();
                var dateOfBirth = DateTime.Parse(Request.Form["dateOfBirth"]);
                var placeOfBirth = Request.Form["placeOfBirth"].ToString();
                var sex = Request.Form["sex"].ToString();
                var civilStatus = Request.Form["civilStatus"].ToString();
                var citizenship = Request.Form["citizenship"].ToString();

                // Contact Information
                var residentialAddress = Request.Form["residentialAddress"].ToString();
                var mobileNumber = Request.Form["mobileNumber"].ToString();
                var emailAddress = Request.Form["emailAddress"].ToString();

                // Educational Background
                var collegeSchool = Request.Form["collegeSchool"].ToString();
                var collegeDegree = Request.Form["collegeDegree"].ToString();

                // Work Experience
                var workExperience = Request.Form["workExperience"].ToString();

                // Skills
                var specialSkills = Request.Form["specialSkills"].ToString();

                // In production: Save all this data to database
                // Associated with the applicationId

                SubmissionSuccess = true;
                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = "An error occurred while submitting your form. Please try again.";
                return Page();
            }
        }
    }
}