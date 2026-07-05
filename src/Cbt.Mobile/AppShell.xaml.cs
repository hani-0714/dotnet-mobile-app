using Cbt.Mobile.Views;

namespace Cbt.Mobile;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        var services = IPlatformApplication.Current!.Services;

        var tabBar = new TabBar();
        tabBar.Items.Add(new ShellContent
        {
            Route = "splash",
            Content = services.GetRequiredService<SplashPage>()
        });
        tabBar.Items.Add(new ShellContent
        {
            Route = "welcome",
            Content = services.GetRequiredService<WelcomePage>()
        });
        Items.Add(tabBar);

        Routing.RegisterRoute("register", typeof(RegistrationOverviewPage));
        Routing.RegisterRoute("register/step1", typeof(RegistrationStep1Page));
        Routing.RegisterRoute("migrate", typeof(MigrateStartPage));
        Routing.RegisterRoute("otp", typeof(OtpEntryPage));
        Routing.RegisterRoute("terms", typeof(PrivacyTermsPage));
        Routing.RegisterRoute("pin", typeof(PinEntryPage));
        Routing.RegisterRoute("biometric", typeof(BiometricPage));
        Routing.RegisterRoute("dashboard", typeof(DashboardPage));
        Routing.RegisterRoute("profile", typeof(ProfilePage));
        Routing.RegisterRoute("change-pin", typeof(ChangePinPage));
        Routing.RegisterRoute("emergency-pin", typeof(EmergencyPinPage));
    }
}
