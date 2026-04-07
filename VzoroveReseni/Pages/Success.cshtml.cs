using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace VzoroveReseni.Pages
{
    // Vzorový model pro stránku po úspěšném odeslání
    public class SuccessModel : PageModel
    {
        // Atribut SupportsGet = true umožňuje načíst parametr z URL adresy (GET query)
        [BindProperty(Name = "predmet", SupportsGet = true)]
        public string OdeslanyPredmet { get; set; } = string.Empty;

        public void OnGet()
        {
            // Hodnota se automaticky namapuje do OdeslanyPredmet díky atributu výše
        }
    }
}
