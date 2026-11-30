using DziennikTreningow.Core.Models;
using DziennikTreningow.Core.ViewModels;

namespace DziennikTreningow.Views;

public partial class WorkoutsPage : ContentPage
{
    private readonly WorkoutsViewModel _viewModel;

    public WorkoutsPage(WorkoutsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadWorkoutsAsync();
    }

    private async void OnWorkoutSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not WorkoutEntry selected)
            return;

        ((CollectionView)sender!).SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(WorkoutDetailPage), new Dictionary<string, object>
        {
            ["Workout"] = selected
        });
    }
}