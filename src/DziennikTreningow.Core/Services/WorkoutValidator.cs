using DziennikTreningow.Core.Models;

namespace DziennikTreningow.Core.Services;

/// <summary>
/// Walidator poprawności danych formularza treningowego.
/// </summary>
public class WorkoutValidator
{
    /// <summary>
    /// Sprawdza poprawność pól wpisu treningowego oraz zawartych w nim ćwiczeń.
    /// </summary>
    public Dictionary<string, string> Validate(WorkoutEntry entry)
    {
        var errors = new Dictionary<string, string>();

        if (string.IsNullOrWhiteSpace(entry.WorkoutName) || entry.WorkoutName.Trim().Length < 2)
            errors[nameof(entry.WorkoutName)] = "Nazwa treningu musi mieć co najmniej 2 znaki.";

        if (entry.Exercises.Count == 0)
            errors[nameof(entry.Exercises)] = "Dodaj przynajmniej jedno ćwiczenie do treningu.";

        for (int i = 0; i < entry.Exercises.Count; i++)
        {
            var ex = entry.Exercises[i];
            if (string.IsNullOrWhiteSpace(ex.Name) || ex.Name.Trim().Length < 2)
                errors[$"Exercise_{i}_Name"] = $"Ćwiczenie #{i + 1}: nazwa musi mieć co najmniej 2 znaki.";

            if (ex.Sets < 1 || ex.Sets > 50)
                errors[$"Exercise_{i}_Sets"] = $"Ćwiczenie #{i + 1}: liczba serii musi wynosić od 1 do 50.";

            if (ex.Reps < 1 || ex.Reps > 500)
                errors[$"Exercise_{i}_Reps"] = $"Ćwiczenie #{i + 1}: liczba powtórzeń musi wynosić od 1 do 500.";

            if (ex.WeightKg < 0 || ex.WeightKg > 1000)
                errors[$"Exercise_{i}_Weight"] = $"Ćwiczenie #{i + 1}: ciężar musi wynosić od 0 do 1000 kg.";
        }

        return errors;
    }
}