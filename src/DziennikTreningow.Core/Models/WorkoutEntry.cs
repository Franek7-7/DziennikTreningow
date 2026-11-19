using System.Text.Json.Serialization;

namespace DziennikTreningow.Core.Models;

/// <summary>
/// Reprezentuje pełną sesję treningową zawierającą listę wielu ćwiczeń.
/// </summary>
public class WorkoutEntry
{
    /// <summary>Unikalny identyfikator treningu.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Nazwa sesji treningowej (np. Push, FBW, Nogi).</summary>
    public string WorkoutName { get; set; } = string.Empty;

    /// <summary>Kategoria treningu (np. Siłowy, Cardio).</summary>
    public string Category { get; set; } = "Siłowy";

    /// <summary>Data wykonania treningu (może być również planowana w przyszłości).</summary>
    public DateTime Date { get; set; } = DateTime.Today;

    /// <summary>Kolekcja ćwiczeń wykonanych podczas treningu.</summary>
    public List<ExerciseItem> Exercises { get; set; } = [];

    /// <summary>Dodatkowe uwagi i notatki do treningu.</summary>
    public string Notes { get; set; } = string.Empty;

    /// <summary>Liczba ćwiczeń w sesji.</summary>
    [JsonIgnore]
    public int ExercisesCount => Exercises.Count;

    /// <summary>Krótki opis listy ćwiczeń wyświetlany na karcie treningu.</summary>
    [JsonIgnore]
    public string SummaryText => Exercises.Count == 0
        ? "Brak ćwiczeń"
        : $"{Exercises.Count} ćw. • {string.Join(", ", Exercises.Take(3).Select(e => e.Name))}{(Exercises.Count > 3 ? "..." : "")}";
}