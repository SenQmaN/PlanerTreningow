# Planer Treningów

Aplikacja desktopowa do planowania i monitorowania treningów, realizowana
w ramach przedmiotu **Programowanie Obiektowe**.

## Opis projektu
Aplikacja pozwala planować treningi, zapisywać ich wyniki i śledzić postępy.

## Funkcjonalności
- zarządzanie katalogiem ćwiczeń i sprzętu,
- tworzenie i edycja planów treningowych,
- rejestrowanie wykonanych treningów i serii,
- pomiary ciała i cele treningowe,
- podgląd postępów.

## Technologie
- C# / .NET 10
- WPF
- Microsoft SQL Server Express

## Wykorzystywane narzędzia
- Visual Studio 2026 Community
- Microsoft SQL Server 2025 Express
- SQL Server Management Studio 18
- GitHub

## Powiązane repozytorium
Baza danych projektu: [PlanerTreningow-BazaDanych](https://github.com/SenQmaN/PlanerTreningow-BazaDanych)

## Uruchomienie
1. Pobrać repozytorium bazy danych i wykonać w SSMS skrypty z folderu `sql`: najpierw `tworzenie_bazy.sql`, potem `dane_przykladowe.sql`.
2. W folderze `PlanerTreningow` skopiować plik `appsettings.przyklad.json` jako `appsettings.json`. Jeśli serwer SQL ma inną nazwę niż `.\SQLEXPRESS`, poprawić ją w tym pliku.
3. Otworzyć `PlanerTreningow.slnx` w Visual Studio i uruchomić projekt klawiszem F5.

Konta testowe: `anowak`, `pkowalski`, `mwisniewska`, hasło dla każdego: `Trening123!`. Nowe konto można założyć w zakładce „Rejestracja”.

## Status
Projekt ukończony.
