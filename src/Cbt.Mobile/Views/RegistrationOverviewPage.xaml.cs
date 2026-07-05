using Cbt.Mobile.Services;

namespace Cbt.Mobile.Views;

public partial class RegistrationOverviewPage
{
    private readonly INavigationService _navigation;

    public RegistrationOverviewPage(INavigationService navigation)
    {
        _navigation = navigation;
        InitializeComponent();
    }

    private async void OnBackClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("..");

    private async void OnContinueClicked(object sender, EventArgs e) =>
        await _navigation.GoToAsync("register/step1");
}
