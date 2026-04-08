using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Time_Bank_V1.Pages
{
    public class TransactionModel : PageModel
    {
            // View Models for the UI
            public decimal CurrentBalance { get; set; }
            public decimal TotalEarned { get; set; }
            public decimal TotalSpent { get; set; }

            public class TransactionViewModel
            {
                public DateTime Date { get; set; }
                public string Description { get; set; } = string.Empty;
                public string Category { get; set; } = string.Empty;
                public string Type { get; set; } = string.Empty;
                public string Status { get; set; } = string.Empty;
                public decimal Hours { get; set; }
            }

            public List<TransactionViewModel> Transactions { get; set; } = new();

            public void OnGet()
            {
                // In reality, this pulls from your DbContext where user matches the current session
                CurrentBalance = 14.5m;
                TotalEarned = 38.0m;
                TotalSpent = 23.5m;

                // Mocked ledger matching the wireframe data
                Transactions = new List<TransactionViewModel>
            {
                new TransactionViewModel { Date = new DateTime(2026, 4, 1), Description = "Lawn mowing — GCO", Category = "Yardwork", Type = "Earned", Status = "Pending", Hours = 2.0m },
                new TransactionViewModel { Date = new DateTime(2026, 3, 28), Description = "Tax assistance — AARP Alachua", Category = "Education", Type = "Earned", Status = "Confirmed", Hours = 3.0m },
                new TransactionViewModel { Date = new DateTime(2026, 3, 22), Description = "Dog walk donation — Maria S.", Category = "Elder care", Type = "Donated", Status = "Confirmed", Hours = -1.0m },
                new TransactionViewModel { Date = new DateTime(2026, 3, 15), Description = "Grocery run — GCO", Category = "Elder care", Type = "Earned", Status = "Confirmed", Hours = 2.0m },
                new TransactionViewModel { Date = new DateTime(2026, 3, 8), Description = "Smartphone tutorial — self", Category = "Technology", Type = "Spent", Status = "Confirmed", Hours = -2.0m }
            };
            }
        }
    }
