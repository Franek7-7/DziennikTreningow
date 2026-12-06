# Dziennik Treningów (.NET MAUI)

Wieloplatformowa aplikacja mobilna i desktopowa napisana w technologii **.NET MAUI**, służąca do rejestrowania, planowania, przeglądania oraz analizowania wieloćwiczeniowych sesji treningowych.

**Autor:** Franciszek Banaszkiewicz

---

## Główne funkcjonalności

* **Wieloćwiczeniowe sesje treningowe:** tworzenie i edycja wpisów zawierających dowolną liczbę ćwiczeń (`ExerciseItem`) w ramach jednego treningu (nazwa ćwiczenia, liczba serii, powtórzeń oraz obciążenie w kg).
* **Planowanie treningów:** możliwość zapisywania zarówno treningów już wykonanych, jak i zaplanowanych na przyszłe daty.
* **Wyszukiwanie i filtrowanie:** dynamiczne filtrowanie listy po kategoriach (*Wszystkie*, *Siłowy*, *Cardio*, *Kalistenika*, *Mobilność*) oraz wyszukiwanie tekstowe po nazwie treningu, ćwiczeniach i notatkach.
* **Walidacja danych:** automatyczna weryfikacja poprawności formularza przed zapisem (wymagana nazwa treningu, minimum jedno ćwiczenie, kontrola zakresów serii `1–50`, powtórzeń `1–500` oraz ciężaru `0–1000 kg`).
* **Trwały zapis lokalny:** asynchroniczna serializacja wpisów do pliku `workouts.json` (`System.Text.Json`) oraz zapamiętywanie preferencji użytkownika (`Preferences`).
* **Statystyki postępów:** automatyczne wyliczanie łącznej liczby treningów, sumy wszystkich wykonanych serii, ulubionej kategorii, aktualnej serii dni treningowych z rzędu (*streak*) oraz rekordowego ćwiczenia z największym obciążeniem.
* **Motyw jasny i ciemny:** przełącznik `Light / Dark` z pełnym dostosowaniem interfejsu, nagłówków nawigacji `Shell` oraz paska tytułu okna.
* **Dane przykładowe:** wbudowany generator przykładowych treningów pozwalający szybko przetestować aplikację.

---

## Technologie i biblioteki

* **.NET 10** / **C# 14**
* **.NET MAUI** (docelowe platformy: `net10.0-windows10.0.19041.0`, `net10.0-android`)
* **CommunityToolkit.Mvvm** (`ObservableProperty`, `RelayCommand`)
* **CommunityToolkit.Maui** (`Snackbar`)
* **xUnit** (testy jednostkowe warstwy logiki)

---

## Architektura i struktura projektu

Projekt został podzielony na trzy niezależne warstwy zgodnie ze wzorcem **MVVM** oraz zasadą wstrzykiwania zależności (**Dependency Injection**):

```text
DziennikTreningow/
├── DziennikTreningow.slnx
├── README.md
├── src/
│   ├── DziennikTreningow.Core/          # Niezależna biblioteka z logiką biznesową
│   │   ├── Models/
│   │   │   ├── ExerciseItem.cs          # Pojedyncze ćwiczenie (nazwa, serie, powtórzenia, ciężar)
│   │   │   ├── WorkoutEntry.cs          # Sesja treningowa z listą ćwiczeń
│   │   │   └── WorkoutStats.cs          # Zagregowane statystyki postępów
│   │   ├── Services/
│   │   │   ├── IPreferencesService.cs
│   │   │   ├── IWorkoutStorageService.cs
│   │   │   ├── JsonWorkoutStorageService.cs
│   │   │   ├── WorkoutAnalyticsService.cs
│   │   │   └── WorkoutValidator.cs
│   │   └── ViewModels/
│   │       ├── StatsViewModel.cs
│   │       ├── WorkoutFormViewModel.cs
│   │       └── WorkoutsViewModel.cs
│   └── DziennikTreningow/               # Warstwa prezentacji .NET MAUI (XAML)
│       ├── Converters/
│       ├── Platforms/
│       ├── Resources/Styles/
│       ├── Services/
│       ├── Views/
│       │   ├── StatsPage.xaml
│       │   ├── WorkoutDetailPage.xaml
│       │   ├── WorkoutFormPage.xaml
│       │   └── WorkoutsPage.xaml
│       ├── App.xaml
│       ├── AppShell.xaml
│       └── MauiProgram.cs
└── tests/
    └── DziennikTreningow.Tests/         # Testy jednostkowe xUnit
        └── WorkoutViewModelsTests.cs

```

---

## Uruchomienie aplikacji

### Wymagania wstępne

* **.NET 10 SDK** z zainstalowanym obciążeniem (*workload*) `maui`
* **Visual Studio 2026** lub wiersz poleceń `dotnet CLI`
* System **Windows 10/11** lub emulator/urządzenie z systemem **Android**

### Pobranie i uruchomienie z wiersza poleceń

1. Sklonuj repozytorium i przejdź do katalogu projektu:
```bash
git clone https://github.com/Franek7-7/DziennikTreningow.git
cd DziennikTreningow

```


2. Uruchom aplikację dla systemu Windows:
```bash
dotnet run --project src/DziennikTreningow/DziennikTreningow.csproj -f net10.0-windows10.0.19041.0

```


3. Budowanie dla platformy Android:
```bash
dotnet build src/DziennikTreningow/DziennikTreningow.csproj -f net10.0-android

```



---

## Testy jednostkowe

Projekt `DziennikTreningow.Tests` zawiera testy jednostkowe weryfikujące dodawanie treningów wieloćwiczeniowych i dat przyszłych, walidację błędów formularza, filtrowanie po kategoriach oraz obliczanie statystyk.

Aby uruchomić testy z głównego katalogu repozytorium:

```bash
dotnet test

```
