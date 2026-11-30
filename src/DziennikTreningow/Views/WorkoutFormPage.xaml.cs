using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using DziennikTreningow.Core.Models;
using DziennikTreningow.Core.ViewModels;

namespace DziennikTreningow.Views;

[QueryProperty(nameof(WorkoutToEdit), "WorkoutToEdit")]
public partial class WorkoutFormPage : ContentPage
{
    private readonly WorkoutFormViewModel _viewModel;

    public WorkoutEntry? WorkoutToEdit
    {
        set => _viewModel.LoadForEdit(value);
    }

    public WorkoutFormPage(WorkoutFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        _viewModel.SaveCompleted += OnSaveCompleted;
    }

    private async Task OnSaveCompleted()
    {
        try
        {
            var snackbarOptions = new SnackbarOptions
            {
                BackgroundColor = Color.FromArgb("#10B981"),
                TextColor = Colors.White,
                CornerRadius = new CornerRadius(10)
            };

            await Snackbar.Make(
                "Trening zapisany pomyślnie!",
                duration: TimeSpan.FromSeconds(2),
                visualOptions: snackbarOptions).Show();
        }
        catch
        {
            await DisplayAlertAsync("Sukces", "Trening zapisany pomyślnie!", "OK");
        }

        _viewModel.LoadForEdit(null);
        await Shell.Current.GoToAsync("//WorkoutsPage");
    }
}