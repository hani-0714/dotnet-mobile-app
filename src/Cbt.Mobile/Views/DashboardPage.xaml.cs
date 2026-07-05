using Cbt.Mobile.Services;
using Cbt.Mobile.ViewModels;

namespace Cbt.Mobile.Views;

public partial class DashboardPage
{
    private readonly ILocalizationService _loc;

    public DashboardPage(DashboardViewModel vm, ILocalizationService localization)
    {
        InitializeComponent();
        BindingContext = vm;
        _loc = localization;
        ApplyTranslations();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        ApplyTranslations();
        if (BindingContext is DashboardViewModel vm)
            await vm.LoadCommand.ExecuteAsync(null);
    }

    void ApplyTranslations()
    {
        var isMalay = _loc.CurrentLanguage == "ms";
        LblPostCategory.Text = isMalay ? "KEWANGAN PERIBADI" : "PERSONAL FINANCE";
        LblPostTitle.Text = isMalay ? "Bina rumah anda. Bersama." : "Build your home. Together.";
        LblPostDesc.Text = isMalay ? "Wujudkan impian anda dengan pembiayaan menarik pada kadar kompetitif." : "Realize your dream with our exciting financing with competitive rates.";
        LblPromoTitle.Text = isMalay ? "Oh My Cashback kembali!" : "Oh My Cashback is back!";
        LblPromoDesc.Text = isMalay ? "Berpeluang memenangi hadiah wang tunai dengan pembiayaan kami!" : "Stand a chance to win cash prize with our financing!";
        LblHome.Text = isMalay ? "Laman" : "Home";
        LblProfile.Text = isMalay ? "Profil" : "Profile";
    }
}
