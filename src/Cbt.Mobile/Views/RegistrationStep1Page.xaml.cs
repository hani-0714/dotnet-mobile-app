using System.Text.RegularExpressions;
using Cbt.Mobile.ViewModels;

namespace Cbt.Mobile.Views;

public partial class RegistrationStep1Page
{
    public RegistrationStep1Page(RegistrationStep1ViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    void OnNameTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (sender is not Entry entry) return;
        var lettersOnly = Regex.Replace(e.NewTextValue ?? "", @"[^a-zA-Z\s]", "");
        if (lettersOnly != e.NewTextValue)
            entry.Text = lettersOnly;
    }

    void OnIcTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (sender is not Entry entry) return;
        var digitsOnly = Regex.Replace(e.NewTextValue ?? "", @"[^\d]", "");
        if (digitsOnly != e.NewTextValue)
            entry.Text = digitsOnly;
    }

    void OnPhoneTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (sender is not Entry entry) return;
        var digitsOnly = Regex.Replace(e.NewTextValue ?? "", @"[^\d\s]", "");
        if (digitsOnly != e.NewTextValue)
            entry.Text = digitsOnly;
    }

    async void OnBackClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("..");
}
