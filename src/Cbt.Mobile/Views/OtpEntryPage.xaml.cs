using Cbt.Mobile.ViewModels;

namespace Cbt.Mobile.Views;

public partial class OtpEntryPage : IQueryAttributable
{
    private readonly OtpViewModel _vm;

    public OtpEntryPage(OtpViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
        vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(OtpViewModel.ErrorMessage))
                ShowErrorBanner(vm.ErrorMessage);
        };
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var mode = query.TryGetValue("mode", out var m) ? m?.ToString() ?? "login" : "login";
        _vm.Initialize(mode, null, null, null, null);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        ErrorBanner.IsVisible = false;
        await _vm.LoadContextAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _vm.Cleanup();
    }

    void ShowErrorBanner(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            ErrorBanner.IsVisible = false;
            return;
        }
        ErrorTitle.Text = "Incorrect OTP";
        ErrorDetail.Text = "Please enter your OTP again";
        ErrorBanner.IsVisible = true;
    }

    void OnDismissError(object? sender, TappedEventArgs e)
    {
        ErrorBanner.IsVisible = false;
        _vm.ErrorMessage = string.Empty;
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        _vm.Cleanup();
        await Shell.Current.GoToAsync("..");
    }
}
