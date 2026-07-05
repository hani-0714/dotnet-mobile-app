using Cbt.Mobile.ViewModels;

namespace Cbt.Mobile.Views;

public partial class PinEntryPage : IQueryAttributable
{
    public PinEntryPage(PinViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (BindingContext is PinViewModel vm && query.TryGetValue("mode", out var mode))
        {
            vm.Mode = mode?.ToString() ?? "login";
            vm.Pin = string.Empty;
            vm.ErrorMessage = string.Empty;
        }
    }

    private async void OnBackClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("..");
}
