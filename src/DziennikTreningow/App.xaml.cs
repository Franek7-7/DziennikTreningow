using DziennikTreningow.Core.Services;

namespace DziennikTreningow;

public partial class App : Application
{
    private readonly IPreferencesService _preferences;

    public App(IPreferencesService preferences)
    {
        InitializeComponent();
        _preferences = preferences;
        UserAppTheme = preferences.IsDarkMode ? AppTheme.Dark : AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new AppShell());
        ApplyTitleBarTheme(window, _preferences.IsDarkMode);
        return window;
    }

    public static void ApplyTitleBarTheme(Window? window, bool isDark)
    {
        if (window is null) return;

        window.TitleBar = new TitleBar
        {
            Title = "Dziennik Treningów",
            BackgroundColor = isDark ? Color.FromArgb("#0F172A") : Color.FromArgb("#F8FAFC"),
            ForegroundColor = isDark ? Colors.White : Color.FromArgb("#0F172A")
        };
    }
}