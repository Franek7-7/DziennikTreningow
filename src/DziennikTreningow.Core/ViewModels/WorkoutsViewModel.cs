using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DziennikTreningow.Core.Models;
using DziennikTreningow.Core.Services;

namespace DziennikTreningow.Core.ViewModels;

/// <summary>
/// ViewModel głównej listy treningów z wyszukiwaniem i filtrowaniem po kategorii.
/// </summary>
public partial class WorkoutsViewModel : ObservableObject
{
    private readonly IWorkoutStorageService _storage;
    private List<WorkoutEntry> _allWorkouts = [];

    /// <summary>Przefiltrowana kolekcja treningów widoczna w UI.</summary>
    public ObservableCollection<WorkoutEntry> Workouts { get; } = [];

    /// <summary>Opcje filtrowania kategorii.</summary>
    public IReadOnlyList<string> CategoryFilters { get; } =
        ["Wszystkie", "Siłowy", "Cardio", "Kalistenika", "Mobilność"];

    [ObservableProperty] private string _selectedFilter = "Wszystkie";
    [ObservableProperty] private string _searchQuery = string.Empty;
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private bool _isEmpty;

    /// <summary>Inicjalizuje ViewModel listy treningów.</summary>
    public WorkoutsViewModel(IWorkoutStorageService storage)
    {
        _storage = storage;
    }

    partial void OnSelectedFilterChanged(string value) => ApplyFilter();
    partial void OnSearchQueryChanged(string value) => ApplyFilter();

    /// <summary>Wczytuje wszystkie zapisane treningi z pliku.</summary>
    [RelayCommand]
    public async Task LoadWorkoutsAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            _allWorkouts = await _storage.GetAllAsync();
            ApplyFilter();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ApplyFilter()
    {
        IEnumerable<WorkoutEntry> query = _allWorkouts.OrderByDescending(w => w.Date);

        if (SelectedFilter != "Wszystkie")
            query = query.Where(w => string.Equals(w.Category, SelectedFilter, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            query = query.Where(w =>
                w.WorkoutName.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ||
                w.Exercises.Any(e => e.Name.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase)) ||
                w.Notes.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase));
        }

        Workouts.Clear();
        foreach (var item in query)
            Workouts.Add(item);

        IsEmpty = Workouts.Count == 0;
    }
}