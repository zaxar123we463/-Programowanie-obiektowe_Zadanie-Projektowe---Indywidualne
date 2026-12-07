# Rejestr sprzętu komputerowego

Konsolowa aplikacja CRUD w C# do prowadzenia ewidencji sprzętu w pracowni. Wpis zawiera identyfikator, nazwę sprzętu i jego lokalizację. Dane są zapisywane w pliku `sprzet.json` w katalogu roboczym programu.

## Uruchomienie

Wymagany jest .NET SDK 8.0. W katalogu projektu wykonaj:

```sh
dotnet build
dotnet run
```

W Visual Studio można otworzyć plik `RejestrSprzetu.csproj` i uruchomić projekt klawiszami Ctrl+F5.

| Opcja | Działanie |
| --- | --- |
| 1 | Wpisz nazwę i lokalizację, aby dodać sprzęt. |
| 2 | Wyświetl zapisane wpisy i ich identyfikatory. |
| 3 | Wskaż ID. Wpisz nowe wartości lub naciśnij Enter przy polach, które chcesz zachować. |
| 4 | Wskaż ID. Wpisz `t`, aby potwierdzić usunięcie. |
| 0 | Zakończ pracę. |

Po każdej udanej zmianie program zapisuje rejestr. Ponowne uruchomienie z tego samego katalogu przywraca ostatni stan. W jednym katalogu można jednocześnie korzystać z jednej instancji programu. Utworzony przez aplikację plik `sprzet.json.lock` może pozostać na dysku. Blokada zwalnia się po zamknięciu programu.
