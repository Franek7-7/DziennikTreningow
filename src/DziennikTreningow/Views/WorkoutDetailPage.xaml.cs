using DziennikTreningow.Core.Models;
using DziennikTreningow.Core.Services;

namespace DziennikTreningow.Views;

[QueryProperty(nameof(Workout), "Workout")]
public partial class WorkoutDetailPage : ContentPage
{
    private readonly IWorkoutStorageService _storage;
    private WorkoutEntry? _workout;

    public WorkoutEntry? Workout
    {
        get => _workout;
        set
        {
            _workout = value;
            OnPropertyChanged();
        }
    }

    public WorkoutDetailPage(IWorkoutStorageService storage)
    {
        InitializeComponent();
        _storage = storage;
        BindingContext = this;
    }

    private async void OnEditClicked(object? sender, EventArgs e)
    {
        if (_workout is null) return;
        await Shell.Current.GoToAsync(nameof(WorkoutFormPage), new Dictionary<string, object>
        {
            ["WorkoutToEdit"] = _workout
        });
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (_workout is null) return;
        bool confirm = await DisplayAlertAsync("Usuwanie treningu", $"Czy na pewno usunąć „{_workout.WorkoutName}”?", "Usuń", "Anuluj");
        if (!confirm) return;

        await _storage.DeleteWorkoutAsync(_workout.Id);
        await Shell.Current.GoToAsync("..");
    }
}