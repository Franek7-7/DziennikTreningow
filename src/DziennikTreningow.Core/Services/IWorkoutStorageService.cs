using DziennikTreningow.Core.Models;

namespace DziennikTreningow.Core.Services;

/// <summary>
/// Interfejs odpowiedzialny za trwały zapis i odczyt wpisów treningowych.
/// </summary>
public interface IWorkoutStorageService
{
    /// <summary>Pobiera wszystkie zapisane treningi.</summary>
    Task<List<WorkoutEntry>> GetAllAsync();

    /// <summary>Dodaje nowy lub aktualizuje istniejący trening.</summary>
    Task SaveWorkoutAsync(WorkoutEntry entry);

    /// <summary>Usuwa trening o wskazanym identyfikatorze.</summary>
    Task DeleteWorkoutAsync(Guid id);
}