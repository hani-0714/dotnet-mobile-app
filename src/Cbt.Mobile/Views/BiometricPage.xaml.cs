using Cbt.Mobile.Services;

namespace Cbt.Mobile.Views;

public partial class BiometricPage
{
    private readonly IApiClient _api;
    private readonly ISessionStore _sessionStore;
    private readonly INavigationService _navigation;
    private bool _busy;

    public BiometricPage(IApiClient api, ISessionStore sessionStore, IBiometricService _, INavigationService navigation)
    {
        InitializeComponent();
        _api = api;
        _sessionStore = sessionStore;
        _navigation = navigation;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var flow = await _sessionStore.GetFlowTypeAsync() ?? "registration";
        var showStep = flow is "registration" or "migration";
        StepLabel.IsVisible = showStep;
        StepBar.IsVisible = showStep;
    }

    private async void OnBackClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("..");

    private async void OnEnableClicked(object sender, EventArgs e) => await CompleteAsync(true);
    private async void OnLaterClicked(object sender, EventArgs e) => await CompleteAsync(false);

    private async Task CompleteAsync(bool enabled)
    {
        if (_busy) return;
        _busy = true;
        try
        {
            var flow = await _sessionStore.GetFlowTypeAsync() ?? "registration";
            await _api.PostFlowAsync($"{flow}/biometric-preference", new { enabled });
            await _sessionStore.SetBiometricEnabledAsync(enabled);
            await _navigation.GoToAsync("//welcome/dashboard");
        }
        catch (ApiException ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
            _busy = false;
        }
    }
}
