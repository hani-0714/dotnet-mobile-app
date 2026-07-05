using Cbt.Mobile.Services;

namespace Cbt.Mobile.Views;

public partial class EmergencyPinPage
{
    private readonly IApiClient _api;
    private readonly ISessionStore _sessionStore;
    private bool _busy;

    public EmergencyPinPage(IApiClient api, ISessionStore sessionStore)
    {
        InitializeComponent();
        _api = api;
        _sessionStore = sessionStore;
    }

    async void OnBackClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("..");

    private async void OnSubmitClicked(object sender, EventArgs e)
    {
        if (_busy) return;
        _busy = true;
        try
        {
            var pin = PinEntry.Text ?? string.Empty;
            var confirm = ConfirmPinEntry.Text ?? string.Empty;

            if (pin.Length != 6 || confirm.Length != 6)
            {
                await DisplayAlert("Validation", "PIN must be 6 digits", "OK");
                return;
            }
            if (pin != confirm)
            {
                await DisplayAlert("Validation", "PINs do not match", "OK");
                return;
            }

            var token = await _sessionStore.GetSessionTokenAsync() ?? string.Empty;
            await _api.PostAsync("security/emergency-pin", new
            {
                pin,
                confirmPin = confirm
            }, token);
            await Shell.Current.GoToAsync("..");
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
