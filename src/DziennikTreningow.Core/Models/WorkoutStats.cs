namespace DziennikTreningow.Core.Models;

/// <summary>
/// Przechowuje zagregowane statystyki treningowe użytkownika.
/// </summary>
public class WorkoutStats
{
    /// <summary>Łączna liczba zapisanych sesji treningowych.</summary>
    public int TotalWorkouts { get; set; }

    /// <summary>Łączna liczba wszystkich ćwiczeń we wszystkich treningach.</summary>
    public int TotalExercises { get; set; }

    /// <summary>Łączna liczba wszystkich serii.</summary>
    public int TotalSets { get; set; }

    /// <summary>Największy podniesiony ciężar pojedynczego ćwiczenia w kg.</summary>
    public double MaxWeightKg { get; set; }

    /// <summary>Nazwa ćwiczenia z rekordowym ciężarem.</summary>
    public string BestExerciseName { get; set; } = "Brak danych";

    /// <summary>Aktualna seria dni z treningiem (streak).</summary>
    public int CurrentStreakDays { get; set; }

    /// <summary>Najczęściej trenowana kategoria.</summary>
    public string FavoriteCategory { get; set; } = "Brak danych";
}