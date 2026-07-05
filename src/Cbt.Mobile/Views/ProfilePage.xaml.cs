using System.Text.RegularExpressions;
using Cbt.Mobile.Services;
using Cbt.Mobile.ViewModels;

namespace Cbt.Mobile.Views;

public partial class ProfilePage
{
    private readonly INavigationService _navigation;
    private bool _isEditingName;
    private bool _isEditingEmail;
    private bool _isEditingPhone;

    public ProfilePage(ProfileViewModel vm, INavigationService navigation)
    {
        InitializeComponent();
        BindingContext = vm;
        _navigation = navigation;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        ResetEditMode();
        if (BindingContext is ProfileViewModel vm)
            await vm.LoadCommand.ExecuteAsync(null);
    }

    void ResetEditMode()
    {
        _isEditingName = false;
        _isEditingEmail = false;
        _isEditingPhone = false;
        NameEntry.IsVisible = false;
        NameLabel.IsVisible = true;
        EmailEntry.IsVisible = false;
        EmailLabel.IsVisible = true;
        PhoneEntry.IsVisible = false;
        PhoneLabel.IsVisible = true;
        SaveBtn.IsVisible = false;
    }

    void ShowSaveButton()
    {
        SaveBtn.IsVisible = _isEditingName || _isEditingEmail || _isEditingPhone;
    }

    void OnEditNameTapped(object? sender, TappedEventArgs e)
    {
        if (BindingContext is not ProfileViewModel vm) return;
        _isEditingName = !_isEditingName;
        NameEntry.IsVisible = _isEditingName;
        NameLabel.IsVisible = !_isEditingName;
        if (_isEditingName)
        {
            vm.EditName = vm.CustomerName;
            NameEntry.Focus();
        }
        ShowSaveButton();
    }

    void OnEditEmailTapped(object? sender, TappedEventArgs e)
    {
        if (BindingContext is not ProfileViewModel vm) return;
        _isEditingEmail = !_isEditingEmail;
        EmailEntry.IsVisible = _isEditingEmail;
        EmailLabel.IsVisible = !_isEditingEmail;
        if (_isEditingEmail)
        {
            vm.EditEmail = vm.Email;
            EmailEntry.Focus();
        }
        ShowSaveButton();
    }

    void OnEditPhoneTapped(object? sender, TappedEventArgs e)
    {
        if (BindingContext is not ProfileViewModel vm) return;
        _isEditingPhone = !_isEditingPhone;
        PhoneEntry.IsVisible = _isEditingPhone;
        PhoneLabel.IsVisible = !_isEditingPhone;
        if (_isEditingPhone)
        {
            vm.EditMobile = vm.MobileNumber;
            PhoneEntry.Focus();
        }
        ShowSaveButton();
    }

    void OnNameTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (sender is not Entry entry) return;
        var lettersOnly = Regex.Replace(e.NewTextValue ?? "", @"[^a-zA-Z\s]", "");
        if (lettersOnly != e.NewTextValue)
            entry.Text = lettersOnly;
    }

    void OnPhoneTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (sender is not Entry entry) return;
        var digitsOnly = Regex.Replace(e.NewTextValue ?? "", @"[^\d\s\+]", "");
        if (digitsOnly != e.NewTextValue)
            entry.Text = digitsOnly;
    }

    async void OnSaveClicked(object? sender, EventArgs e)
    {
        if (BindingContext is not ProfileViewModel vm) return;

        var emailChanged = _isEditingEmail && vm.EditEmail != vm.Email;
        var phoneChanged = _isEditingPhone && vm.EditMobile != vm.MobileNumber;

        if (emailChanged || phoneChanged)
        {
            await vm.SaveProfileAsync(
                _isEditingName ? vm.EditName : null,
                emailChanged ? vm.EditEmail : null,
                phoneChanged ? vm.EditMobile : null);

            if (phoneChanged)
            {
                await _navigation.GoToAsync("otp?mode=profile-mobile");
                return;
            }
            if (emailChanged)
            {
                await _navigation.GoToAsync("otp?mode=profile-email");
                return;
            }
        }
        else
        {
            await vm.SaveProfileAsync(
                _isEditingName ? vm.EditName : null,
                null, null);
        }

        ResetEditMode();
        await vm.LoadCommand.ExecuteAsync(null);
    }

    async void OnBackClicked(object sender, EventArgs e) =>
        await Shell.Current.GoToAsync("..");
}
