using Cbt.Mobile.Models;
using Cbt.Mobile.Services;

namespace Cbt.Mobile.Views;

public partial class PrivacyTermsPage
{
    private readonly IApiClient _api;
    private readonly ISessionStore _sessionStore;
    private readonly INavigationService _navigation;
    private bool _busy;

    public PrivacyTermsPage(IApiClient api, ISessionStore sessionStore, INavigationService navigation)
    {
        InitializeComponent();
        _api = api;
        _sessionStore = sessionStore;
        _navigation = navigation;
        AgreeCheckBox.CheckedChanged += (_, e) => NextButton.IsEnabled = e.Value;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var flow = await _sessionStore.GetFlowTypeAsync() ?? "registration";
        StepBarContainer.IsVisible = flow is "registration" or "migration";

        try
        {
            var terms = await _api.GetAsync<LegalContentDto>("content/terms?lang=en");
            TermsLabel.Text = terms?.Content ?? "Terms and conditions content is not available at this time.";
        }
        catch
        {
            TermsLabel.Text = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Aliquam non facilisis nisi. " +
                "Phasellus tincidunt lacus vel lacus ornare condimentum. Nam auctor fermentum erat, nec fermentum " +
                "sapien dictum eu. Nunc porta, urna sed suscipit pulvinar, turpis purus scelerisque orci, vel placerat " +
                "tellus velit non lacus. Suspendisse accumsan nisi porta, tincidunt velit eu, vulputate sem. Cras ex lorem, " +
                "bibendum sed cursus a, feugiat quis nisi. Phasellus tristique scelerisque felis. Phasellus iaculis " +
                "at mi eget volutpat.\n\nPellentesque et mi a urna congue fermentum vitae vel urna. Pellentesque " +
                "habitant morbi tristique senectus et netus et malesuada fames ac turpis egestas.";
        }
    }

    private async void OnBackClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("..");

    private async void OnAcceptClicked(object sender, EventArgs e)
    {
        if (!AgreeCheckBox.IsChecked || _busy) return;
        _busy = true;
        try
        {
            var flow = await _sessionStore.GetFlowTypeAsync() ?? "registration";
            await _api.PostFlowAsync($"{flow}/accept-terms");
            await _navigation.GoToAsync("pin?mode=create");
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
