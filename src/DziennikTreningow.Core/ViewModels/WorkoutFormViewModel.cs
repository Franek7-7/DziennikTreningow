using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DziennikTreningow.Core.Models;
using DziennikTreningow.Core.Services;

namespace DziennikTreningow.Core.ViewModels;

/// <summary>
/// ViewModel formularza dodawania i edycji wieloćwiczeniowej sesji treningowej.
/// </summary>
public partial class WorkoutFormViewModel : ObservableObject
{
    private readonly IWorkoutStorageService _storage;
    private readonly WorkoutValidator _validator = new();
    private Guid? _editingId;

    /// <summary>Zdarzenie wywoływane po poprawnym zapisie treningu.</summary>
    public event Func<Task>? SaveCompleted;

    /// <summary>Dostępne kategorie treningu.</summary>
    public IReadOnlyList<string> Categories { get; } = ["Siłowy", "Cardio", "Kalistenika", "Mobilność"];

    /// <summary>Dynamiczna lista ćwiczeń w bieżącym formularzu.</summary>
    public ObservableCollection<ExerciseItem> Exercises { get; } = [];

    [ObservableProperty] private string _pageTitle = "Nowy trening";
    [ObservableProperty] private string _workoutName = string.Empty;
    [ObservableProperty] private string _selectedCategory = "Siłowy";
    [ObservableProperty] private DateTime _date = DateTime.Today;
    [ObservableProperty] private string _notes = string.Empty;
    [ObservableProperty] private string? _validationMessage;

    /// <summary>Inicjalizuje formularz z jednym pustym ćwiczeniem startowym.</summary>
    public WorkoutFormViewModel(IWorkoutStorageService storage)
    {
        _storage = storage;
        Exercises.Add(new ExerciseItem());
    }

    /// <summary>Wczytuje istniejący trening do edycji lub resetuje formularz dla nowego wpisu.</summary>
    public void LoadForEdit(WorkoutEntry? entry)
    {
        ValidationMessage = null;
        Exercises.Clear();

        if (entry is null)
        {
            _editingId = null;
            PageTitle = "Nowy trening";
            WorkoutName = string.Empty;
            SelectedCategory = "Siłowy";
            Date = DateTime.Today;
            Notes = string.Empty;
            Exercises.Add(new ExerciseItem());
            return;
        }

        _editingId = entry.Id;
        PageTitle = "Edytuj trening";
        WorkoutName = entry.WorkoutName;
        SelectedCategory = entry.Category;
        Date = entry.Date;
        Notes = entry.Notes;

        foreach (var ex in entry.Exercises)
        {
            Exercises.Add(new ExerciseItem
            {
                Name = ex.Name,
                Sets = ex.Sets,
                Reps = ex.Reps,
                WeightKg = ex.WeightKg
            });
        }

        if (Exercises.Count == 0)
            Exercises.Add(new ExerciseItem());
    }

    [RelayCommand]
    private void AddExercise()
    {
        Exercises.Add(new ExerciseItem());
    }

    [RelayCommand]
    private void RemoveExercise(ExerciseItem? item)
    {
        if (item is null || Exercises.Count <= 1)
            return;

        Exercises.Remove(item);
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        var preparedExercises = Exercises
            .Where(e => !string.IsNullOrWhiteSpace(e.Name))
            .Select(e => new ExerciseItem
            {
                Name = e.Name.Trim(),
                Sets = e.Sets,
                Reps = e.Reps,
                WeightKg = e.WeightKg
            })
            .ToList();

        var entry = new WorkoutEntry
        {
            Id = _editingId ?? Guid.NewGuid(),
            WorkoutName = WorkoutName.Trim(),
            Category = SelectedCategory,
            Date = Date,
            Exercises = preparedExercises,
            Notes = Notes.Trim()
        };

        var errors = _validator.Validate(entry);
        if (errors.Count > 0)
        {
            ValidationMessage = errors.Values.First();
            return;
        }

        ValidationMessage = null;
        await _storage.SaveWorkoutAsync(entry);

        if (SaveCompleted is not null)
            await SaveCompleted.Invoke();
    }
}