using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Time_Bank_V1.Pages
{
    public class OffersModel : PageModel
    {
        public class OfferViewModel
        {
            public string Title { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public string Category { get; set; } = string.Empty;
            public string ProviderInitials { get; set; } = string.Empty;
            public string Availability { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
        }

        public List<OfferViewModel> OffersList { get; set; } = new();

        public void OnGet()
        {
            // Mock data reflecting the wireframes
            OffersList = new List<OfferViewModel>
            {
                new OfferViewModel { Title = "Tax preparation assistance", Description = "Certified accountant offering free tax prep help for simple returns. Great with seniors.", Category = "Education", ProviderInitials = "MR", Availability = "Weekends", Status = "Active" },
                new OfferViewModel { Title = "Transportation / errands", Description = "Available for rides to appointments or grocery stores.", Category = "Transportation", ProviderInitials = "TK", Availability = "Mon/Wed/Fri mornings", Status = "Active" }
            };
        }
    }
}

