using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesZpracovaniPozadavku.Models;

namespace RazorPagesZpracovaniPozadavku.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;

    // ZADÁNÍ: Přidejte property pro Zpravu s atributem [BindProperty]
    // ZADÁNÍ: Přidejte property pro signalizaci chyby (např. bool)

    public IndexModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }

    public void OnGet()
    {
        // ZADÁNÍ: Předvyplňte předmět zprávy ("Dotaz z Webu")
    }

    public IActionResult OnPost()
    {
        // ZADÁNÍ: Implementujte validaci. Pokud jsou pole prázdná, vraťte Page() a nastavte chybu.
        // ZADÁNÍ: Pokud je vše v pořádku, proveďte PRG přesměrování na Success s parametrem.
        
        return Page(); // Dočasný návrat
    }
}
