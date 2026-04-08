using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace Time_Bank_V1.Pages
{
    public class IndexModel : PageModel
    {
        // --- 1. Login Models ---
        public class LoginModel
        {
            [Required(ErrorMessage = "Email is required.")]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Password is required.")]
            public string Password { get; set; } = string.Empty;

            public bool RememberMe { get; set; }
        }

        [BindProperty]
        public LoginModel LoginInput { get; set; } = new LoginModel();


        // --- 2. Registration Models ---
        public class RegisterModel
        {
            [Required]
            [Display(Name = "First Name")]
            public string FirstName { get; set; } = string.Empty;

            [Required]
            [Display(Name = "Last Name")]
            public string LastName { get; set; } = string.Empty;

            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            public string? Phone { get; set; }

            [Required]
            public string AccountType { get; set; } = "Member";

            [Required]
            [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
            public string Password { get; set; } = string.Empty;

            public bool IsGuardian { get; set; }

            [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree to the terms.")]
            public bool AgreeToTerms { get; set; }
        }

        [BindProperty]
        public RegisterModel RegisterInput { get; set; } = new RegisterModel();


        // --- Page Handlers ---

        public void OnGet()
        {
            // Just load the page
        }

        // Triggered when the "Sign In" form is submitted
        public IActionResult OnPostLogin()
        {
            // Clear register errors so they don't show up on the login form
            ModelState.Remove(nameof(RegisterInput));

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // TODO: Actually authenticate the user against the database here
            // var user = _context.Users.FirstOrDefault(u => u.Email == LoginInput.Email);

            // On success, redirect to the dashboard
            return RedirectToPage("/Dashboard/Index");
        }

        // Triggered when the "Create account" form is submitted
        public IActionResult OnPostRegister()
        {
            // Clear login errors so they don't show up on the register form
            ModelState.Remove(nameof(LoginInput));

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // TODO: Create the new user in the database here
            // var newUser = new User { FirstName = RegisterInput.FirstName, ... };
            // _context.Users.Add(newUser);
            // await _context.SaveChangesAsync();

            // On success, redirect to the dashboard
            return RedirectToPage("/Dashboard/Index");
        }
    }
}
