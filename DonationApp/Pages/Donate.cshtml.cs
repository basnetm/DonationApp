using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DonationApp.Pages
{
    public class DonateModel : PageModel
    {
        [BindProperty]
        public string DonorName { get; set; }

        [BindProperty]
        public string Organization { get; set; }

        [BindProperty]
        public decimal Amount { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            string transactionUuid = Guid.NewGuid().ToString();

            return RedirectToPage("/EsewaRedirect", new
            {
                amount = Amount,
                donorName = DonorName,
                organization = Organization,
                transactionUuid = transactionUuid
            });
        }
    }
}