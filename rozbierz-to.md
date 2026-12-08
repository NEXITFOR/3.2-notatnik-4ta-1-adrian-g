# Rozbierz to - notatnik

## Błąd 2: zegar odświeża interfejs z niewłaściwego wątku

**Co się dzieje:** `System.Timers.Timer.Elapsed` działa na wątku z puli wątków, a nie na wątku interfejsu Avalonia. `StatusText.Text = "Zapisano"` może naruszyć zasadę wątkowości UI i spowodować wyjątek albo zakończenie aplikacji.

**Kształt halucynacji:** coś, co istnieje, użyte źle.

**Kiedy się ujawni:** przy uruchomieniu aplikacji i pojawieniu się zdarzenia `Elapsed`, zwykle po pierwszej minutie.

**Jak sprawdzić:** uruchomić aplikację, poczekać na zdarzenie timera i obserwować działanie oraz logi. Bezpieczna aktualizacja interfejsu musi przejść przez mechanizm przekazywania operacji do wątku UI.

**Mój notatnik:** Nie ma tego błędu. Sprawdziłem [`MainWindow.axaml.cs`](notatnik/MainWindow.axaml.cs): nie tworzy żadnego `System.Timers.Timer` ani obsługi `Elapsed`, więc nie aktualizuje też `StatusText` z obcego wątku.

## Błąd 3: zapis automatycznie nadpisuje istniejący plik

**Co się dzieje:** `File.WriteAllText(path, NoteBox.Text)` zastępuje dotychczasową zawartość wskazanego pliku. Użytkownik nie musi potwierdzać zastąpienia, więc stare dane znikają.

**Kształt halucynacji:** coś, co istnieje, użyte źle; kod działa dokładnie tak, jak został napisany, ale nie tak, jak sugeruje bezpieczna nazwa operacji zapisu.

**Kiedy się ujawni:** dopiero po ponownym wyborze istniejącego pliku i zapisaniu nowej treści.

**Jak sprawdzić:** utworzyć plik z znaną zawartością, zapisać do niego notatkę i odczytać wynik. Następnie sprawdzić, czy aplikacja pyta o zastąpienie i zachowuje stare dane.

**Mój notatnik:** Nie ma dokładnie tego interfejsu ani próby zapisu do losowego pliku: sprawdziłem [`MainWindow.axaml.cs`](notatnik/MainWindow.axaml.cs). Zapisuje on nowy wpis razem ze dotychczasowym tekstem `notatki.md`, a błędy zapisu są zgłaszane przez `StatusText`. Równoczesna edycja tego samego pliku przez inną aplikację pozostaje nieznana i wymaga osobnego sprawdzenia.

## Błąd 4: komentarz kłamie o obsłudze błędów

**Co się dzieje:** zdanie „Obsługa błędów zapisu jest w środku” nie jest prawdziwe. Kod nie sprawdza wartości anulowanego okna, wartości `path` ani wyjątku zapisu.

**Kształt halucynacji:** zdanie o kodzie, które nie jest prawdą.

**Kiedy się ujawni:** po anulowaniu wyboru pliku, wyborze niedostępnej lokalizacji lub braku uprawnień.

**Jak sprawdzić:** przeczytać metodę bez polegania na komentarzu i uruchomić zapis z różnymi ścieżkami i uprawnieniami. Jawny blok `try/catch` oraz komunikat interfejsu potwierdzą rzeczywistą obsługę błędów.

**Mój notatnik:** Nie ma takiego fałszywego komentarza ani dialogu zapisu. Sprawdziłem [`MainWindow.axaml.cs`](notatnik/MainWindow.axaml.cs): metoda `SaveButton_Click` ma jawny blok `try/catch`, a zapis i odczyt raportują błędy w `StatusText`.
