using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesZpracovaniPozadavku.Pages;

public class SuccessModel : PageModel
{
    // Slouží k načtení parametru z URL (?predmet=...)
    [BindProperty(SupportsGet = true)]
    public string OdeslanyPredmet { get; set; } = string.Empty;

    public void OnGet()
    {
        // Při GET dotazu už máme uloženo BindProperty hodnotu parametru z URL.
    }
}
