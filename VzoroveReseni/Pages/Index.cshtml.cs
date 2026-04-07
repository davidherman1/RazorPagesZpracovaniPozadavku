using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VzoroveReseni.Models; // Odkaz na model v této složce

namespace VzoroveReseni.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public Zprava NovaZprava { get; set; } = new Zprava();

        public bool MaChybu { get; set; }

        public void OnGet()
        {
            NovaZprava = new Zprava
            {
                Predmet = "Dotaz z Webu (VZOR)",
                Text = ""
            };
            MaChybu = false;
        }

        public IActionResult OnPost()
        {
            // Manuální validace
            if (string.IsNullOrWhiteSpace(NovaZprava.Predmet) || string.IsNullOrWhiteSpace(NovaZprava.Text))
            {
                MaChybu = true;
                return Page();
            }

            // PRG (Post-Redirect-Get) na stránku "Success"
            // Upozornění: Pro účely ukázky se odkazujeme na stránku v této podsložce
            return RedirectToPage("Success", new { predmet = NovaZprava.Predmet });
        }
    }
}
