using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace Time_Bank_V1.Pages
{
    public class TimeLogModel : PageModel
    {// Input model for binding the form data
        public class TimeLogInputModel
        {
            [Required(ErrorMessage = "Please select a match.")]
            public int? MatchId { get; set; }

            [Required]
            [Range(0.25, 24, ErrorMessage = "Hours must be between 0.25 and 24.")]
            public decimal Hours { get; set; }

            [Required]
            public string TransactionType { get; set; } = "Earned";

            [DataType(DataType.Date)]
            public DateTime ServiceDate { get; set; } = DateTime.Today;

            [StringLength(500)]
            public string? Notes { get; set; }
        }

        [BindProperty]
        public TimeLogInputModel LogEntry { get; set; } = new TimeLogInputModel();

        public void OnGet()
        {
            // Page load logic (e.g., populating dropdowns from DB)
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page(); // Return to form with validation errors
            }

            // In a real application, map the LogEntry to your TimeTransaction entity and save to DB
            // var transaction = new TimeTransaction { ... };
            // _context.TimeTransactions.Add(transaction);
            // await _context.SaveChangesAsync();

            return RedirectToPage("/Dashboard/Index"); // Redirect on success
        }
    }
}