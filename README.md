# Katalog na trzech ekranach i plik reguł (Zadanie 3.3)

Aplikacja desktopowa w Avalonia UI obsługująca katalog własnego zbioru w pliku `dane/pozycje.txt` (format `tytuł;rok;ocena`, kodowanie UTF-8) na trzech ekranach w jednym oknie:
1. **Lista pozycji** (`MainWindow.axaml` / `MainWindow.axaml.cs`) — wczytuje pozycje z pliku i zawiera ręcznie dopisany przycisk **Policz** (`OnCountClick`).
2. **Szczegóły wybranej pozycji** (`DetailsView.axaml` / `DetailsView.axaml.cs`).
3. **Formularz dodawania nowej pozycji** (`AddItemView.axaml` / `AddItemView.axaml.cs`).

Zasady projektu znajdują się w pliku [AGENTS.md](AGENTS.md).

## Wyniki sprawdzenia reguł świeżą sesją

* **Liczba reguł złamanych przy pierwszym sprawdzeniu świeżą sesją (ekran 2 — szczegóły):** **2 z 7** (ogólnikowy zapis „Krótkie metody” oraz brak doprecyzowanego wymogu bezparametrowego konstruktora dla `UserControl`, co spowodowało ostrzeżenie `AVLN3001` przy `DetailsView` oraz rozrośnięcie metody inicjalizacji).
* **Liczba reguł złamanych przy ostatnim sprawdzeniu świeżą sesją (ekran 3 — formularz dodawania, po poprawieniu `AGENTS.md`):** **0 z 8** (wszystkie reguły zostały dotrzymane, kompilacja bez ostrzeżeń i błędów).

## Plik reguł w dokumentacji mojego edytora

* **Edytor:** Antigravity IDE
* **Data sprawdzenia:** 2026-12-03
* **Dokumentacja / źródło:** wbudowana dokumentacja Antigravity Customization System (`agy-customizations`) oraz specyfikacja standardu [AGENTS.md](https://agents.md/)
* **Nazwa pliku z zasadami projektu:** `AGENTS.md`, `GEMINI.md` oraz pliki `.agents/rules/*.md` (opcjonalnie `.agents/rules.json`).
* **Gdzie musi leżeć:** w głównym katalogu repozytorium (obok `.git`) albo w dowolnym podkatalogu po drodze od bieżącego katalogu roboczego w górę do korzenia repozytorium (ładowanie hierarchiczne; reguły globalne leżą w `~/.gemini/config/`).
* **Czy edytor czyta `AGENTS.md`:** **Tak** — Antigravity IDE natywnie wykrywa i dołącza `AGENTS.md` do zapytań.

### Porównanie z drugim narzędziem (Cursor)
* **Źródło:** [Cursor Docs — Rules](https://cursor.com/docs/context/rules) (sprawdzone 2026-12-03).
* Cursor ma własny format `.cursor/rules/*.mdc`, ale **również czyta `AGENTS.md`** z głównego folderu projektu. Ten sam plik `AGENTS.md` działa więc w obu narzędziach bez żadnego przepisywania.
