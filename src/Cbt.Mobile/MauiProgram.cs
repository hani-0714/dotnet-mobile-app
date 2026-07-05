using Cbt.Mobile.Services;
using Cbt.Mobile.ViewModels;
using Cbt.Mobile.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Cbt.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("Poppins-Regular.ttf", "PoppinsRegular");
                fonts.AddFont("Poppins-Bold.ttf", "PoppinsBold");
                fonts.AddFont("Poppins-SemiBold.ttf", "PoppinsSemiBold");
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        var baseUrl = "https://localhost:7089";

        try
        {
            using var stream = FileSystem.OpenAppPackageFileAsync("appsettings.json").GetAwaiter().GetResult();
            var config = new ConfigurationBuilder().AddJsonStream(stream).Build();
            baseUrl = config["ApiSettings:BaseUrl"] ?? baseUrl;
        }
        catch
        {
            // Use default API URL when packaged config is unavailable during startup.
        }

        builder.Services.AddSingleton<ILocalizationService, LocalizationService>();
        builder.Services.AddSingleton<ISessionStore, SessionStore>();
        builder.Services.AddSingleton<IBiometricService, BiometricService>();
        builder.Services.AddSingleton<INavigationService, NavigationService>();

        builder.Services.AddHttpClient<IApiClient, ApiClient>(client =>
        {
            client.BaseAddress = new Uri(baseUrl);
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        });

        builder.Services.AddTransient<WelcomeViewModel>();
        builder.Services.AddTransient<RegistrationStep1ViewModel>();
        builder.Services.AddTransient<OtpViewModel>();
        builder.Services.AddTransient<PinViewModel>();
        builder.Services.AddTransient<DashboardViewModel>();
        builder.Services.AddTransient<ProfileViewModel>();

        builder.Services.AddTransient<SplashPage>();
        builder.Services.AddTransient<WelcomePage>();
        builder.Services.AddTransient<RegistrationOverviewPage>();
        builder.Services.AddTransient<RegistrationStep1Page>();
        builder.Services.AddTransient<MigrateStartPage>();
        builder.Services.AddTransient<OtpEntryPage>();
        builder.Services.AddTransient<PrivacyTermsPage>();
        builder.Services.AddTransient<PinEntryPage>();
        builder.Services.AddTransient<BiometricPage>();
        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddTransient<ProfilePage>();
        builder.Services.AddTransient<ChangePinPage>();
        builder.Services.AddTransient<EmergencyPinPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
