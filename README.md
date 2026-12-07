# Katalog

Aplikacja Avalonia z trzema ekranami: lista pozycji, szczegóły wybranej pozycji i formularz dodawania.

## Uruchomienie

```powershell
dotnet restore
dotnet run
```

Dane znajdują się w `dane/pozycje.txt`. Każda linia ma format `tytuł;rok;ocena`.

## Sprawdzenie reguł świeżą sesją

- Liczba reguł złamanych przy pierwszym sprawdzeniu świeżą sesją: 0
- Liczba reguł złamanych po ostatnim przepisaniu: 0

Te liczby odnoszą się do tej wersji projektu; pełny, uczciwy test wymaga osobnej świeżej sesji dla każdego ekranu.

## Instrukcje dla edytora

Edytor: Visual Studio Code (Copilot).

- Nazwa pliku: `AGENTS.md`
- Położenie: główny folder repozytorium (obok pliku projektu i `README.md`)
- Wsparcie: tak, VS Code obsługuje `AGENTS.md` jako plik instrukcji projektu dla obsługiwanych harnessów agentów.
- Dokumentacja: [Use custom instructions in VS Code](https://code.visualstudio.com/docs/agent-customization/custom-instructions), sprawdzona 7 grudnia 2026
