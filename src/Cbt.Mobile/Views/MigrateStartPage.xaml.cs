using Cbt.Mobile.Services;

namespace Cbt.Mobile.Views;

public partial class MigrateStartPage
{
    private readonly IApiClient _api;
    private readonly ISessionStore _sessionStore;
    private readonly INavigationService _navigation;
    private bool _busy;

    public MigrateStartPage(IApiClient api, ISessionStore sessionStore, INavigationService navigation)
    {
        InitializeComponent();
        _api = api;
        _sessionStore = sessionStore;
        _navigation = navigation;
    }

    async void OnBackClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("..");

    private async void OnStartClicked(object sender, EventArgs e)
    {
        if (_busy) return;
        _busy = true;
        try
        {
            var ic = IcEntry.Text ?? string.Empty;
            if (ic.Length != 12)
            {
                await DisplayAlert("Validation", "IC Number must be 12 digits", "OK");
                return;
            }
            await _sessionStore.SetFlowTypeAsync("migration");
            var response = await _api.PostFlowAsync("migration/start", new { icNumber = ic });
            await _navigation.GoToAsync($"otp?mode=migration-mobile&step={response.CurrentStep}");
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
