using System.Text.RegularExpressions;
using Cbt.Mobile.ViewModels;
using Cbt.Mobile.Services;
using System.ComponentModel;

namespace Cbt.Mobile.Views;

public partial class WelcomePage
{
    private readonly WelcomeViewModel _vm;
    private readonly ILocalizationService _loc;

    public WelcomePage(WelcomeViewModel vm, ILocalizationService localization)
    {
        InitializeComponent();
        _vm = vm;
        _loc = localization;
        BindingContext = vm;
        vm.PropertyChanged += OnVmPropertyChanged;

        UpdateLoginButton(vm.CanLogin);
        ApplyTranslations();
    }

    void OnVmPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(WelcomeViewModel.CanLogin) or nameof(WelcomeViewModel.IcNumber))
            UpdateLoginButton(_vm.CanLogin);
    }

    void UpdateLoginButton(bool canLogin)
    {
        LoginBtn.BackgroundColor = canLogin ? Color.FromArgb("#9C27B0") : Color.FromArgb("#E8E8E8");
    }

    void OnIcTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (sender is not Entry entry) return;
        var digitsOnly = Regex.Replace(e.NewTextValue ?? "", @"[^\d]", "");
        if (digitsOnly != e.NewTextValue)
            entry.Text = digitsOnly;
    }

    void OnEnglishClicked(object? sender, EventArgs e)
    {
        _vm.SelectEnglishCommand.Execute(null);
        EnLangBtn.BackgroundColor = Color.FromArgb("#9C27B0");
        EnLangBtn.TextColor = Colors.White;
        MyLangBtn.BackgroundColor = Color.FromArgb("#F5F5F5");
        MyLangBtn.TextColor = Color.FromArgb("#757575");
        ApplyTranslations();
    }

    void OnMalayClicked(object? sender, EventArgs e)
    {
        _vm.SelectMalayCommand.Execute(null);
        MyLangBtn.BackgroundColor = Color.FromArgb("#9C27B0");
        MyLangBtn.TextColor = Colors.White;
        EnLangBtn.BackgroundColor = Color.FromArgb("#F5F5F5");
        EnLangBtn.TextColor = Color.FromArgb("#757575");
        ApplyTranslations();
    }

    void ApplyTranslations()
    {
        var isMalay = _loc.CurrentLanguage == "ms";
        LblWelcome.Text = isMalay ? "Selamat Datang ke\nKoperasi Tentera" : "Welcome to\nKoperasi Tentera";
        LblIcNumber.Text = isMalay ? "NOMBOR IC" : "IC NUMBER";
        IcEntry.Placeholder = isMalay ? "Sila masukkan nombor IC" : "Please enter IC number";
        LoginBtn.Text = isMalay ? "LOG MASUK" : "LOGIN";
        LblNewUser.Text = isMalay ? "Baru di Koperasi Tentera? " : "New to Koperasi Tentera? ";
        LblRegister.Text = isMalay ? "Daftar sekarang" : "Register now";
        LblPromoTitle.Text = isMalay ? "Oh My Cashback kembali!" : "Oh My Cashback is back!";
        LblPromoDesc.Text = isMalay ? "Berpeluang memenangi hadiah wang tunai dengan pembiayaan kami!" : "Stand a chance to win cash prize with our financing!";
    }
}
