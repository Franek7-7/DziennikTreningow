using DziennikTreningow.Core.Models;

namespace DziennikTreningow.Core.Services;

/// <summary>
/// Serwis obliczający statystyki treningowe oraz ciągłość dni treningowych (streak).
/// </summary>
public class WorkoutAnalyticsService
{
    /// <summary>
    /// Oblicza pełne podsumowanie na podstawie listy wpisów treningowych.
    /// </summary>
    public WorkoutStats CalculateStats(IEnumerable<WorkoutEntry> workouts, DateTime? referenceDate = null)
    {
        var list = workouts.ToList();
        if (list.Count == 0)
            return new WorkoutStats();

        var today = (referenceDate ?? DateTime.Today).Date;
        var allExercises = list.SelectMany(w => w.Exercises).ToList();
        var maxExercise = allExercises.OrderByDescending(e => e.WeightKg).FirstOrDefault();

        var favoriteCategory = list
            .GroupBy(w => w.Category)
            .OrderByDescending(g => g.Count())
            .First().Key;

        return new WorkoutStats
        {
            TotalWorkouts = list.Count,
            TotalExercises = allExercises.Count,
            TotalSets = allExercises.Sum(e => e.Sets),
            MaxWeightKg = maxExercise?.WeightKg ?? 0,
            BestExerciseName = maxExercise is { WeightKg: > 0 }
                ? $"{maxExercise.Name} ({maxExercise.WeightKg:0.#} kg)"
                : (allExercises.FirstOrDefault()?.Name ?? "Brak danych"),
            CurrentStreakDays = CalculateStreak(list.Select(w => w.Date.Date), today),
            FavoriteCategory = favoriteCategory
        };
    }

    private static int CalculateStreak(IEnumerable<DateTime> dates, DateTime today)
    {
        var pastOrTodayDates = dates
            .Where(d => d <= today)
            .Distinct()
            .OrderByDescending(d => d)
            .ToList();

        if (pastOrTodayDates.Count == 0 || (today - pastOrTodayDates[0]).TotalDays > 1)
            return 0;

        int streak = 1;
        for (int i = 0; i < pastOrTodayDates.Count - 1; i++)
        {
            if ((pastOrTodayDates[i] - pastOrTodayDates[i + 1]).TotalDays == 1)
                streak++;
            else
                break;
        }
        return streak;
    }
}