using MauiSecureBanking.ViewModels;

namespace MauiSecureBanking.Views;

public partial class DashboardPage : ContentPage
{
    private readonly DashboardViewModel _vm;
    private bool _initialized;

    public DashboardPage(DashboardViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_initialized) return;
        _initialized = true;
        await _vm.RefreshAsync();
    }
}
