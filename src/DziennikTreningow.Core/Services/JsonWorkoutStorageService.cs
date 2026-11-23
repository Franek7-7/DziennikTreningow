using System.Text.Json;
using DziennikTreningow.Core.Models;

namespace DziennikTreningow.Core.Services;

/// <summary>
/// Implementacja trwałego zapisu danych w pliku JSON w katalogu aplikacji.
/// </summary>
public class JsonWorkoutStorageService : IWorkoutStorageService
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

    /// <summary>
    /// Inicjalizuje serwis wskazując ścieżkę pliku JSON.
    /// </summary>
    /// <param name="directoryPath">Katalog zapisu (np. FileSystem.AppDataDirectory).</param>
    public JsonWorkoutStorageService(string directoryPath)
    {
        _filePath = Path.Combine(directoryPath, "workouts.json");
    }

    /// <inheritdoc />
    public async Task<List<WorkoutEntry>> GetAllAsync()
    {
        if (!File.Exists(_filePath))
            return [];

        await using var stream = File.OpenRead(_filePath);
        var items = await JsonSerializer.DeserializeAsync<List<WorkoutEntry>>(stream, _jsonOptions);
        return items?.OrderByDescending(x => x.Date).ToList() ?? [];
    }

    /// <inheritdoc />
    public async Task SaveWorkoutAsync(WorkoutEntry entry)
    {
        var all = await GetAllAsync();
        var existingIndex = all.FindIndex(x => x.Id == entry.Id);

        if (existingIndex >= 0)
            all[existingIndex] = entry;
        else
            all.Add(entry);

        await WriteAllAsync(all);
    }

    /// <inheritdoc />
    public async Task DeleteWorkoutAsync(Guid id)
    {
        var all = await GetAllAsync();
        all.RemoveAll(x => x.Id == id);
        await WriteAllAsync(all);
    }

    private async Task WriteAllAsync(List<WorkoutEntry> entries)
    {
        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, entries, _jsonOptions);
    }
}