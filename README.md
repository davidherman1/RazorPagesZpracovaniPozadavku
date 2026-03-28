# Cvičení: Razor Pages – Zpracování požadavků

## Popis
Vytvoř webovou aplikaci v ASP.NET Core (Razor Pages), která demonstruje zpracování HTTP GET a POST požadavků, vázání dat z formuláře (Data Binding) a správné přesměrování po úspěšném odeslání dat (návrhový vzor PRG - Post-Redirect-Get).
Aplikace bude obsahovat jednoduchý kontaktní formulář pro odeslání "zprávy".

## Datový model
Vytvoř třídu `Zprava` ve složce `Models`:
```csharp
public class Zprava
{
    public string Predmet { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
}
```

## Úkoly k vypracování (Stránky a Endpointy)

### 1. Úvodní stránka s formulářem (`Index.cshtml` a `Index.cshtml.cs`)
- **Backend model stránky (`PageModel`):**
  - Vytvoř vlastnost `NovaZprava` (typu `Zprava`) a atributem `[BindProperty]` ji propoj s formulářem odeslaným přes metodu POST.
  - Vytvoř bool vlastnost (např. `MaChybu`) pro detekci chyb ve formuláři, defaultně na `false`.
  - V metodě `OnGet()` předvyplň pole *Předmět* výchozí hodnotou (např. "Dotaz z Webu").
- **Design formuláře (`HTML`):**
  - Vytvoř formulář odesílající se metodou `POST`.
  - Obsahuje `<input>` pro *Předmět* a `<textarea>` pro *Text*. K vygenerování name atributů z modelu použij `asp-for="NovaZprava.Predmet"` atd.
  - Přidej na stránku varovnou chybovou hlášku (`class="alert alert-danger"`), kterou pomocí `@if` zobrazíš pouze v případě nedovyplněného formuláře (`MaChybu == true`).
- **Zpracování odeslaných dat (`OnPost`):**
  - Ošetři metodu pro POST požadavek.
  - Vlož bezpečnostní podmínku manuální validace: pokud je *Předmět* nebo *Text* prázdný, nastav `MaChybu = true` a vrať znovu ten samý pohled (pomocí `return Page()`).
  - Pokud data vyplněná jsou, využij návrhový vzor **PRG (Post-Redirect-Get)** na ochranu před dvojitým odesláním. Místo vykreslení stránky klienta přesměruj pomocí `return RedirectToPage(...)` na stránku `Success` a do parametrů předej odesílaný Předmět.

### 2. Stránka s oznámením o uložení (`Success.cshtml` a `Success.cshtml.cs`)
- **Příjem a zobrazení dat:**
  - V backend modelu přidej novou vlastnost `OdeslanyPredmet`. Přidej jí atribut `[BindProperty(SupportsGet = true)]`, ať umí číst URL (GET parametr zaslaný z hlavní stránky).
  - V HTML kódu této stránky vypiš uživateli hezké oznámení, že "Zpráva s předmětem __{název předmětu}__ byla v pořádku zpracována."
  - Doplň na stránku odkazové tlačítko (`<a asp-page="Index">`), po jehož kliknutí se uživatel dostane zpět na hlavní stránku s formulářem.

## Poznámky
- Cílem příkladu je pochopit jak funguje Data Binding se vstupy. Uvědomte si rozdíl mezi vrácením IActionResultu přes `Page()` (uživatel chybně vyplnil dotazník, vracíme error obrazovku) a `RedirectToPage()` (po úspěšném uložení dotazníku přesuneme uživatele dál pro ochranu formuláře).
- V normální produkční aplikaci byste místo ruční podmínky použili validaci přes *Data Annotations* (`[Required]`, `ModelState.IsValid`). To navazuje v dalších lekcích, proto to tu teď řešíme skrze prosté `if` a pomocnou bool proměnnou.
