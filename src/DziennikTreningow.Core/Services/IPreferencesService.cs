namespace DziennikTreningow.Core.Services;

/// <summary>
/// Abstrakcja ustawień użytkownika przechowywanych w Preferences.
/// </summary>
public interface IPreferencesService
{
    /// <summary>Czy włączony jest ciemny motyw aplikacji.</summary>
    bool IsDarkMode { get; set; }

    /// <summary>Domyślna kategoria wybierana w formularzu nowego treningu.</summary>
    string DefaultCategory { get; set; }
}