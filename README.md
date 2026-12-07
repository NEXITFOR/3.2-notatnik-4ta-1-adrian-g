# Notatnik Avalonia

## Uruchomienie

```powershell
dotnet run --project notatnik\notatnik.csproj
```

Notatki zapisują się do `notatki.md` w bieżącym katalogu projektu jako UTF-8.
Najstarszy wpis jest na końcu pliku, a najnowszy jako pierwszy.

## Powtorka rundy

Runda 4 uruchomiona ponownie bez zmiany prośby: `rundy/runda-4-powtorka.md`.
W powtorce zachowano ten sam format i trzy warianty przykladów, ale znaczniki czasu
pozostaja inne. Niewielka czesc różnic miedzy rundami 1–4 mogła wynikać z niedeterministyczności
modelu, nawet gdyby tekst prośby był identyczny; dlatego samo „wygląda inaczej”
nie jest dowodem na skuteczność jednej instrukcji.

## Rada producenta modelu

Anthropic zaleca używać przykładów wejścia i oczekiwanego wyjścia oraz trzymać
dane pomocnicze oddzielnie od instrukcji:
[Prompt engineering overview](https://platform.claude.com/docs/en/build-with-claude/prompt-engineering/claude-prompting-best-practices),
odczytano 7 grudnia 2026. Rada pokazala, że jednoznaczny format i oddzielenie
przykładu od treści notatki upraszczają poprawne generowanie wpisów i odczytywanie
wyniku z aplikacji.

## Obsluga bledu zapisu

SaveButton uzywa bloku `try/catch`. Jesli `notatki.md` jest tylko do odczytu,
lub folder lub dysk uniemożliwiają zapis, aplikacja pokazuje komunikat pod przyciskiem
i nie zamyka okna. Po przywróceniu możliwości zapisu ponowna próba pokazuje "Zapisano".
