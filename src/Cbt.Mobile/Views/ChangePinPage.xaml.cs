using Cbt.Mobile.Services;

namespace Cbt.Mobile.Views;

public partial class ChangePinPage
{
    private readonly IApiClient _api;
    private readonly ISessionStore _sessionStore;
    private bool _busy;

    public ChangePinPage(IApiClient api, ISessionStore sessionStore)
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
            var current = CurrentPinEntry.Text ?? string.Empty;
            var newPin = NewPinEntry.Text ?? string.Empty;
            var confirm = ConfirmPinEntry.Text ?? string.Empty;

            if (current.Length != 6 || newPin.Length != 6 || confirm.Length != 6)
            {
                await DisplayAlert("Validation", "All PINs must be 6 digits", "OK");
                return;
            }
            if (newPin != confirm)
            {
                await DisplayAlert("Validation", "New PIN and Confirm PIN do not match", "OK");
                return;
            }
            if (newPin == current)
            {
                await DisplayAlert("Validation", "New PIN must be different from current PIN", "OK");
                return;
            }

            var token = await _sessionStore.GetSessionTokenAsync() ?? string.Empty;
            await _api.PostAsync("security/change-pin", new
            {
                currentPin = current,
                newPin,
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
