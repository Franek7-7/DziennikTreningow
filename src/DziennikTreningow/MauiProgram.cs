using CommunityToolkit.Maui;
using DziennikTreningow.Core.Services;
using DziennikTreningow.Core.ViewModels;
using DziennikTreningow.Views;

namespace DziennikTreningow;

/// <summary>
/// Punkt wejścia i konfiguracja kontenera Dependency Injection aplikacji .NET MAUI.
/// </summary>
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Serwisy
        builder.Services.AddSingleton<IWorkoutStorageService>(_ =>
            new JsonWorkoutStorageService(FileSystem.AppDataDirectory));
        builder.Services.AddSingleton<IPreferencesService, MauiPreferencesService>();
        builder.Services.AddSingleton<WorkoutValidator>();
        builder.Services.AddSingleton<WorkoutAnalyticsService>();

        // ViewModele
        builder.Services.AddTransient<WorkoutsViewModel>();
        builder.Services.AddTransient<WorkoutFormViewModel>();
        builder.Services.AddTransient<StatsViewModel>();

        // Widoki
        builder.Services.AddTransient<WorkoutsPage>();
        builder.Services.AddTransient<WorkoutFormPage>();
        builder.Services.AddTransient<WorkoutDetailPage>();
        builder.Services.AddTransient<StatsPage>();

        return builder.Build();
    }
}

/// <summary>
/// Implementacja ustawień z wykorzystaniem Microsoft.Maui.Storage.Preferences.
/// </summary>
public class MauiPreferencesService : IPreferencesService
{
    public bool IsDarkMode
    {
        get => Preferences.Default.Get("is_dark_mode", false);
        set => Preferences.Default.Set("is_dark_mode", value);
    }

    public string DefaultCategory
    {
        get => Preferences.Default.Get("default_category", "Siłowy");
        set => Preferences.Default.Set("default_category", value);
    }
}