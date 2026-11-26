using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DziennikTreningow.Core.Models;
using DziennikTreningow.Core.Services;

namespace DziennikTreningow.Core.ViewModels;

/// <summary>
/// ViewModel ekranu statystyk i ustawień aplikacji.
/// </summary>
public partial class StatsViewModel : ObservableObject
{
    private readonly IWorkoutStorageService _storage;
    private readonly IPreferencesService _preferences;
    private readonly WorkoutAnalyticsService _analytics = new();

    /// <summary>Zdarzenie zmiany motywu (jasny/ciemny).</summary>
    public event Action<bool>? ThemeChanged;

    [ObservableProperty] private WorkoutStats _stats = new();
    [ObservableProperty] private int _totalWorkouts;
    [ObservableProperty] private int _totalExercises;
    [ObservableProperty] private int _totalSets;
    [ObservableProperty] private string _topExercise = "Brak danych";
    [ObservableProperty] private string _favoriteCategory = "Brak danych";
    [ObservableProperty] private int _currentStreakDays;
    [ObservableProperty] private bool _isDarkMode;

    /// <summary>Inicjalizuje ViewModel statystyk.</summary>
    public StatsViewModel(IWorkoutStorageService storage, IPreferencesService preferences)
    {
        _storage = storage;
        _preferences = preferences;
        _isDarkMode = _preferences.IsDarkMode;
    }

    partial void OnIsDarkModeChanged(bool value)
    {
        _preferences.IsDarkMode = value;
        ThemeChanged?.Invoke(value);
    }

    /// <summary>Przelicza aktualne statystyki na podstawie zapisanych treningów.</summary>
    [RelayCommand]
    public async Task RefreshStatsAsync()
    {
        var all = await _storage.GetAllAsync();
        var calculated = _analytics.CalculateStats(all);

        Stats = calculated;
        TotalWorkouts = calculated.TotalWorkouts;
        TotalExercises = calculated.TotalExercises;
        TotalSets = calculated.TotalSets;
        TopExercise = calculated.BestExerciseName;
        FavoriteCategory = calculated.FavoriteCategory;
        CurrentStreakDays = calculated.CurrentStreakDays;
    }

    [RelayCommand]
    private async Task LoadSampleDataAsync()
    {
        var samples = new List<WorkoutEntry>
        {
            new()
            {
                WorkoutName = "Push – Klatka i barki",
                Category = "Siłowy",
                Date = DateTime.Today.AddDays(-2),
                Exercises =
                [
                    new ExerciseItem { Name = "Wyciskanie sztangi leżąc", Sets = 4, Reps = 8, WeightKg = 80 },
                    new ExerciseItem { Name = "Wyciskanie hantli nad głowę", Sets = 3, Reps = 10, WeightKg = 22 },
                    new ExerciseItem { Name = "Wznosy bokiem", Sets = 4, Reps = 15, WeightKg = 10 }
                ],
                Notes = "Dobry progres na sztandze"
            },
            new()
            {
                WorkoutName = "Pull – Plecy i biceps",
                Category = "Siłowy",
                Date = DateTime.Today.AddDays(-1),
                Exercises =
                [
                    new ExerciseItem { Name = "Podciąganie na drążku", Sets = 4, Reps = 8, WeightKg = 0 },
                    new ExerciseItem { Name = "Wiosłowanie sztangą", Sets = 4, Reps = 10, WeightKg = 70 }
                ]
            },
            new()
            {
                WorkoutName = "Bieg interwałowy",
                Category = "Cardio",
                Date = DateTime.Today,
                Exercises =
                [
                    new ExerciseItem { Name = "Bieg tempowy 5 km", Sets = 1, Reps = 1, WeightKg = 0 }
                ],
                Notes = "Tempo 4:45/km"
            }
        };

        foreach (var sample in samples)
            await _storage.SaveWorkoutAsync(sample);

        await RefreshStatsAsync();
    }
}