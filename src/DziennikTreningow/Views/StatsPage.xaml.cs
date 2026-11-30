using DziennikTreningow.Core.ViewModels;

namespace DziennikTreningow.Views;

public partial class StatsPage : ContentPage
{
    private readonly StatsViewModel _viewModel;

    public StatsPage(StatsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        _viewModel.ThemeChanged += dark =>
        {
            if (Application.Current is not null)
            {
                Application.Current.UserAppTheme = dark ? AppTheme.Dark : AppTheme.Light;
                App.ApplyTitleBarTheme(Application.Current.Windows.FirstOrDefault(), dark);
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.RefreshStatsAsync();
    }
}