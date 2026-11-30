using DziennikTreningow.Views;

namespace DziennikTreningow;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(WorkoutDetailPage), typeof(WorkoutDetailPage));
        Routing.RegisterRoute(nameof(WorkoutFormPage), typeof(WorkoutFormPage));
    }
}