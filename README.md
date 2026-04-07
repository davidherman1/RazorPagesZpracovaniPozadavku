# Cvičení: Razor Pages – Zpracování požadavků

## Cíl
Cílem tohoto cvičení je vytvořit funkční ASP.NET Core aplikaci (Razor Pages) pro odesílání zpráv. Procvičíte si práci s formuláři, vázání dat (binding), manuální validaci a implementaci návrhového vzoru **PRG (Post-Redirect-Get)**.

---

## Zadání

### 1. Datový model
Ve složce `Models` vytvořte třídu `Zprava`, která bude obsahovat:
- Vlastnost pro **Předmět** zprávy.
- Vlastnost pro **Text** zprávy.
(Obě vlastnosti budou typu `string`).

### 2. Hlavní stránka s formulářem (`Index`)
Na úvodní stránce implementujte formulář pro vytvoření nové zprávy:
- **Backend (`IndexModel`):**
  - Připravte vlastnost pro model zprávy a zajistěte její propojení s modelem stránky (binding).
  - Vytvořte logiku pro detekci chyb (např. pomocí boolean proměnné).
  - Metoda `OnGet` by měla předvyplnit pole *Předmět* výchozím textem.
- **Frontend (HTML):**
  - Formulář musí využívat metodu `POST`.
  - Pro generování názvů ovládacích prvků použijte příslušné `asp-` tagy.
  - Implementujte zobrazení chybového hlášení (např. pomocí Bootstrap alertu), které se vykreslí pouze v případě, že se odeslání nepovedlo kvůli chybějícím datům.
- **Zpracování odeslání (`OnPost`):**
  - Pokud je *Předmět* nebo *Text* prázdný, zůstaňte na stránce a zobrazte varovné hlášení.
  - Pokud jsou data vyplněna, přesměrujte uživatele na stránku `Success` a předejte jí informaci o předmětu zprávy.
  - **Důležité:** Implementujte vzor **PRG (Post-Redirect-Get)**, aby se předešlo duplicitnímu odeslání formuláře při obnovení stránky (F5).

### 3. Stránka s potvrzením (`Success`)
Tato stránka slouží k potvrzení úspěšného zpracování:
- Stránka musí umět přijmout informaci o odeslaném předmětu (např. z URL parametru) a zobrazit ji uživateli.
- Příklad výpisu: *"Zpráva s předmětem {Předmět} byla v pořádku zpracována."*
- Doplňte odkaz/tlačítko pro návrat na úvodní stránku s formulářem.

---

## Technické poznámky a tipy
- Zaměřte se na rozdíl mezi metodami `Page()` (zůstává na aktuální adrese) a `RedirectToPage()` (přesměrování na jinou adresu).
- Pro zobrazení předmětu na Success stránce využijte atribut, který umožňuje automaticky načíst data z URL (query string).
- Pro toto cvičení nepoužívejte validaci pomocí *Data Annotations* (např. `[Required]`), vše ošetřete pomocí podmínek v kódu.

---


