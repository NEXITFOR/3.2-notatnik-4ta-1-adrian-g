# Dziennik weryfikacji

## 2026-09-22 - budowa 2, przyjęte bez sprawdzenia

- Przyjęte: zapis notatek działał po wygenerowaniu kodu, ale nie został poprzednio sprawdzony pełny zapis, ponowne uruchomienie ani odczyt polskich znaków.
- Przyjęte: lokalizacja `notatki.md` była uznana za poprawną na podstawie kodu bez sprawdzenia zachowania po uruchomieniu aplikacji.
- Nie wiadomo: czy build jest czysty, czy aplikacja uruchamia się w tym środowisku i czy po ponownym uruchomieniu wszystkie wpisy są odtwarzane.

## 2026-12-08 - notatnik

- Sprawdzone: `dotnet build notatnik/notatnik.csproj` - 0 błędów, 0 ostrzeżeń.
- Sprawdzone: aplikacja została uruchomiona jako proces; proces działał co najmniej przez 3 sekundy i nie zakończył się podczas startu.
- Sprawdzone: kod zapisuje nowy wpis na początku pliku `notatki.md`, zachowuje dotychczasową treść i zapisuje tekst UTF-8 bez BOM. To sprawdzenie potwierdzono w `SaveButton_Click`.
- Nie wiadomo: co się stanie, gdy ten sam plik `notatki.md` będzie równocześnie otwarty i zmieniany przez inny program.

## Nazwa wymagająca dokumentacji

- Nazwa: `AppContext.BaseDirectory`.
- Dokumentacja: Microsoft Learn, .NET API, klasa `AppContext`, właściwość `BaseDirectory`, odczyt 2026-12-08: https://learn.microsoft.com/dotnet/api/system.appcontext.basedirectory
- Wynik: właściwość zwraca katalog startowy bieżącego procesu hostującego. W notatniku pomaga wyznaczyć katalog projektu podczas wyszukiwania pliku `notatki.md`.
