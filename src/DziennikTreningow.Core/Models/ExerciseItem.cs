using CommunityToolkit.Mvvm.ComponentModel;

namespace DziennikTreningow.Core.Models;

/// <summary>
/// Reprezentuje pojedyncze ćwiczenie wchodzące w skład sesji treningowej.
/// </summary>
public partial class ExerciseItem : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    private string _name = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    private int _sets = 3;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    private int _reps = 10;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    private double _weightKg;

    /// <summary>Czytelne podsumowanie parametrów ćwiczenia.</summary>
    public string Summary => WeightKg > 0
        ? $"{Sets} × {Reps} @ {WeightKg:0.#} kg"
        : $"{Sets} × {Reps} (masa własna)";
}