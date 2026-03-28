using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesZpracovaniPozadavku.Models;

namespace RazorPagesZpracovaniPozadavku.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;

    // [BindProperty] slouží ke správnému namapování dat odeslaných POST metodou z formuláře do tohoto objektu.
    [BindProperty]
    public Zprava NovaZprava { get; set; } = new Zprava();

    public bool MaChybu { get; set; }

    public IndexModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }

    // Metoda spuštěná při GET požadavku (načtení stránky)
    public void OnGet()
    {
        // Předvyplnění dat, volitelně
        NovaZprava = new Zprava
        {
            Predmet = "Dotaz z Webu",
            Text = ""
        };
        MaChybu = false;
    }

    // Metoda spuštěná při odeslání HTML formuláře (POST požadavek)
    // Návratový typ IActionResult umožňuje různou odezvu, např. Page() nebo RedirectToPage()
    public IActionResult OnPost()
    {
        // Jednoduchá validace namísto TagHelpers/Data Annotations, která bude u druhého zadání
        if (string.IsNullOrWhiteSpace(NovaZprava.Predmet) || string.IsNullOrWhiteSpace(NovaZprava.Text))
        {
            MaChybu = true;
            // Vracíme tu stejnou stránku, ale protože je MaChybu true, zobrazí se alert.
            // Zde se demonstruje návratová metoda Page()
            return Page();
        }

        // Zde by kód případně ukládal data do databáze, odeslal email apod.

        // Pokud to dopadlo dobře, provede se tzv. PRG pattern (Post-Redirect-Get).
        // Přesměruje se uživatel na stránku "Success", aby nemohl formulář odeslat znovu obnovením stránky.
        // Zde se demonstruje návratová metoda RedirectToPage()
        return RedirectToPage("Success", new { predmet = NovaZprava.Predmet });
    }
}
