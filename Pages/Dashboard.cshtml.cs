using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Time_Bank_V1.Pages
{
    public class DashboardModel : PageModel
    {   // Inject your DbContext here when ready
        // private readonly AccDbContext _context;
        // public IndexModel(AccDbContext context) { _context = context; }

        public decimal CurrentBalance { get; set; }
        public int ActiveMatchesCount { get; set; }
        public int PendingConfirmationsCount { get; set; }
        public void OnGet()
        {// In a real app, fetch these from the database using the logged-in User's ID
         // var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            CurrentBalance = 14.5m;
            ActiveMatchesCount = 3;
            PendingConfirmationsCount = 2;
        }
    }
}
