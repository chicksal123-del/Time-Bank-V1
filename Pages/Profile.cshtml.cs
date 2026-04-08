using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Time_Bank_V1.Pages.Profile
{
    public class IndexModel : PageModel
    {
        // 1. Define the ViewModel for the Form
        public class ProfileInputModel
        {
            [Required]
            public string FirstName { get; set; } = string.Empty;

            [Required]
            public string LastName { get; set; } = string.Empty;

            [Required, EmailAddress]
            public string Email { get; set; } = string.Empty;

            public string? PhoneNumber { get; set; }

            [Required]
            public string City { get; set; } = string.Empty;

            [Required]
            public string ZipCode { get; set; } = string.Empty;

            public string PreferredLanguage { get; set; } = "English";

            // Availability Arrays (Index 0 = Monday, Index 6 = Sunday)
            public bool[] MorningAvailability { get; set; } = new bool[7];
            public bool[] AfternoonAvailability { get; set; } = new bool[7];
            public bool[] EveningAvailability { get; set; } = new bool[7];

            // Notifications
            public bool NotifyInApp { get; set; }
            public bool NotifyMatchAlerts { get; set; }
            public bool NotifySms { get; set; }
        }

        [BindProperty]
        public ProfileInputModel Input { get; set; } = new ProfileInputModel();

        public void OnGet()
        {
            // TODO: In a real app, fetch the user from the database and populate the 'Input' object.
            // Example of pre-filling data based on the wireframe:
            Input.FirstName = "Jane";
            Input.LastName = "Doe";
            Input.Email = "jane@example.com";
            Input.PhoneNumber = "(352) 555-0181";
            Input.City = "Gainesville";
            Input.ZipCode = "32601";
            Input.PreferredLanguage = "English";

            Input.NotifyInApp = true;
            Input.NotifyMatchAlerts = true;

            // Pre-fill some availability (e.g., Mon/Wed/Fri mornings)
            Input.MorningAvailability[0] = true; // Mon
            Input.MorningAvailability[2] = true; // Wed
            Input.MorningAvailability[4] = true; // Fri

            Input.EveningAvailability[5] = true; // Sat
            Input.EveningAvailability[6] = true; // Sun
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page(); // Return with validation errors
            }

            // TODO: Save to database.
            // Map the Input properties back to your User, User_Skill, and Availability entities here.

            // Provide user feedback
            TempData["SuccessMessage"] = "Your profile has been updated successfully.";

            return RedirectToPage();
        }
    }
}