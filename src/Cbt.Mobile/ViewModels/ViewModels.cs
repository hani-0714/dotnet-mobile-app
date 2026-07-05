using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Cbt.Mobile.Services;

namespace Cbt.Mobile.ViewModels;

public partial class BaseViewModel(ISessionStore sessionStore, ILocalizationService localization) : ObservableObject
{
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private bool _isBusy;

    protected ISessionStore SessionStore { get; } = sessionStore;
    protected ILocalizationService Localization { get; } = localization;

    protected async Task RunSafeAsync(Func<Task> action)
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;
            await action();
        }
        catch (ApiException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Cannot connect to the server. Please start the API first by running .\\scripts\\run-api.ps1";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}

public partial class WelcomeViewModel(IApiClient api, ISessionStore sessionStore, ILocalizationService localization, INavigationService navigation)
    : BaseViewModel(sessionStore, localization)
{
    [ObservableProperty] private string _icNumber = string.Empty;

    public bool CanLogin => IcNumber.Length == 12 && IcNumber.All(char.IsDigit);
    public bool IsEnglish => Localization.CurrentLanguage == "en";

    partial void OnIcNumberChanged(string value)
    {
        OnPropertyChanged(nameof(CanLogin));
        LoginCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand(CanExecute = nameof(CanLogin))]
    private async Task LoginAsync()
    {
        await RunSafeAsync(async () =>
        {
            var response = await api.PostFlowAsync("auth/login/initiate", new { icNumber = IcNumber });
            var step = response.CurrentStep;

            switch (step)
            {
                case "MobileOtp":
                    await navigation.GoToAsync("otp?mode=login");
                    break;
                case "PinVerify":
                default:
                    await navigation.GoToAsync("pin?mode=login");
                    break;
            }
        });
    }

    [RelayCommand]
    private async Task RegisterAsync()
    {
        await RunSafeAsync(async () => await navigation.GoToAsync("register"));
    }

    [RelayCommand]
    private async Task MigrateAsync()
    {
        await RunSafeAsync(async () => await navigation.GoToAsync("migrate"));
    }

    [RelayCommand]
    private void SelectEnglish()
    {
        localization.SetLanguage("en");
        OnPropertyChanged(nameof(IsEnglish));
    }

    [RelayCommand]
    private void SelectMalay()
    {
        localization.SetLanguage("ms");
        OnPropertyChanged(nameof(IsEnglish));
    }
}

public partial class RegistrationStep1ViewModel(IApiClient api, ISessionStore sessionStore, ILocalizationService localization, INavigationService navigation)
    : BaseViewModel(sessionStore, localization)
{
    [ObservableProperty] private string _customerName = string.Empty;
    [ObservableProperty] private string _icNumber = string.Empty;
    [ObservableProperty] private string _mobileNumber = string.Empty;
    [ObservableProperty] private string _email = string.Empty;
    [ObservableProperty] private string _countryCode = "+60";

    [RelayCommand]
    private async Task ContinueAsync()
    {
        if (string.IsNullOrWhiteSpace(CustomerName) || CustomerName.Length < 2)
        {
            ErrorMessage = "Enter your full name (at least 2 characters)";
            return;
        }
        if (!Regex.IsMatch(CustomerName, @"^[a-zA-Z\s]+$"))
        {
            ErrorMessage = "Name must contain only letters";
            return;
        }
        if (IcNumber.Length != 12 || !IcNumber.All(char.IsDigit))
        {
            ErrorMessage = $"IC number must be exactly 12 digits ({IcNumber.Length}/12)";
            return;
        }
        if (string.IsNullOrWhiteSpace(MobileNumber) || MobileNumber.Count(char.IsDigit) < 7)
        {
            ErrorMessage = "Enter a valid mobile number (at least 7 digits)";
            return;
        }
        if (string.IsNullOrWhiteSpace(Email) || !Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            ErrorMessage = "Enter a valid email address (e.g. name@example.com)";
            return;
        }

        await RunSafeAsync(async () =>
        {
            await SessionStore.SetFlowTypeAsync("registration");
            var fullPhone = CountryCode + MobileNumber.TrimStart('+');
            var response = await api.PostFlowAsync("registration/step1", new
            {
                customerName = CustomerName,
                icNumber = IcNumber,
                mobileNumber = fullPhone,
                email = Email,
                preferredLanguage = Localization.CurrentLanguage
            });
            await SessionStore.SetCustomerNameAsync(CustomerName);
            await SessionStore.SetEmailAsync(Email);
            await SessionStore.SetMobileAsync(fullPhone);
            await navigation.GoToAsync($"otp?mode=register-mobile&step={response.CurrentStep}");
        });
    }
}

public partial class OtpViewModel(IApiClient api, ISessionStore sessionStore, ILocalizationService localization, INavigationService navigation)
    : BaseViewModel(sessionStore, localization)
{
    [ObservableProperty] private string _code = string.Empty;
    [ObservableProperty] private string _maskedDestination = string.Empty;
    [ObservableProperty] private string _mode = "login";
    [ObservableProperty] private int _resendSeconds;
    private CancellationTokenSource? _timerCts;

    public string ResendLabel => ResendSeconds > 0
        ? $"RESEND {ResendSeconds / 60}:{ResendSeconds % 60:D2}"
        : "RESEND";

    public bool CanResend => ResendSeconds <= 0;
    public bool IsEmailMode => Mode.Contains("email", StringComparison.OrdinalIgnoreCase);
    public string OtpIcon => IsEmailMode ? "✉" : "📱";
    public bool CanVerify => Code.Length == 4;

    partial void OnResendSecondsChanged(int value)
    {
        OnPropertyChanged(nameof(ResendLabel));
        OnPropertyChanged(nameof(CanResend));
        ResendCommand.NotifyCanExecuteChanged();
    }

    partial void OnModeChanged(string value)
    {
        OnPropertyChanged(nameof(IsEmailMode));
        OnPropertyChanged(nameof(OtpIcon));
    }

    partial void OnCodeChanged(string value)
    {
        OnPropertyChanged(nameof(CanVerify));
        VerifyCommand.NotifyCanExecuteChanged();
    }

    public async Task LoadContextAsync()
    {
        var (phone, email, resend, devOtp) = await SessionStore.GetOtpContextAsync();
        MaskedDestination = IsEmailMode ? (email ?? MaskedDestination) : (phone ?? MaskedDestination);
        if (string.IsNullOrWhiteSpace(MaskedDestination))
            MaskedDestination = IsEmailMode ? "ma•••@•••••.com" : "•• •• •• 6675";
        if (!string.IsNullOrEmpty(devOtp)) Code = devOtp;
        StartResendTimer(resend > 0 ? resend : 120);
    }

    public void Initialize(string mode, string? maskedPhone, string? maskedEmail, int? resend, string? devOtp)
    {
        StopResendTimer();
        Mode = mode;
        Code = string.Empty;
        ErrorMessage = string.Empty;
        if (!string.IsNullOrEmpty(maskedPhone)) MaskedDestination = maskedPhone;
        else if (!string.IsNullOrEmpty(maskedEmail)) MaskedDestination = maskedEmail;
        if (resend.HasValue) ResendSeconds = resend.Value;
        if (!string.IsNullOrEmpty(devOtp)) Code = devOtp;
    }

    public void Cleanup() => StopResendTimer();

    private void StartResendTimer(int seconds)
    {
        StopResendTimer();
        ResendSeconds = seconds;
        _timerCts = new CancellationTokenSource();
        var token = _timerCts.Token;
        _ = Task.Run(async () =>
        {
            try
            {
                while (ResendSeconds > 0 && !token.IsCancellationRequested)
                {
                    await Task.Delay(1000, token);
                    if (!token.IsCancellationRequested)
                        MainThread.BeginInvokeOnMainThread(() => ResendSeconds--);
                }
            }
            catch (OperationCanceledException) { }
        }, token);
    }

    private void StopResendTimer()
    {
        _timerCts?.Cancel();
        _timerCts?.Dispose();
        _timerCts = null;
    }

    [RelayCommand(CanExecute = nameof(CanVerify))]
    private async Task VerifyAsync()
    {
        await RunSafeAsync(async () =>
        {
            var path = Mode switch
            {
                "register-mobile" => "registration/verify-mobile-otp",
                "register-email" => "registration/verify-email-otp",
                "migration-mobile" => "migration/verify-mobile-otp",
                "migration-email" => "migration/verify-email-otp",
                "profile-mobile" => "profile/verify-mobile-otp",
                "profile-email" => "profile/verify-email-otp",
                _ => "auth/login/verify-otp"
            };
            var response = await api.PostFlowAsync(path, new { code = Code });
            StopResendTimer();
            await NavigateNextAsync(response);
        });
    }

    [RelayCommand(CanExecute = nameof(CanResend))]
    private async Task ResendAsync()
    {
        await RunSafeAsync(async () =>
        {
            var channel = IsEmailMode ? "email" : "phone";
            var response = await api.PostFlowAsync("otp/resend", new { channel });
            Code = string.Empty;
            StartResendTimer(response.ResendAvailableInSeconds ?? 120);
        });
    }

    [RelayCommand]
    private async Task ChangeEmailAsync()
    {
        StopResendTimer();
        await Shell.Current.GoToAsync("..");
    }

    private async Task NavigateNextAsync(Models.FlowResponseModel response)
    {
        switch (response.CurrentStep)
        {
            case "EmailOtp":
                var emailMode = Mode.StartsWith("migration") ? "migration-email"
                    : Mode.StartsWith("profile") ? "profile-email"
                    : "register-email";
                Mode = emailMode;
                Code = string.Empty;
                ErrorMessage = string.Empty;
                MaskedDestination = response.MaskedEmail ?? MaskedDestination;
                StartResendTimer(response.ResendAvailableInSeconds ?? 120);
                break;
            case "Terms":
                await navigation.GoToAsync("terms");
                break;
            case "PinCreate":
                await navigation.GoToAsync("pin?mode=create");
                break;
            case "PinVerify":
                await navigation.GoToAsync("pin?mode=login");
                break;
            case "Complete":
            default:
                if (Mode.StartsWith("profile"))
                    await Shell.Current.GoToAsync("..");
                else
                    await navigation.GoToAsync("//welcome/dashboard");
                break;
        }
    }
}

public partial class PinViewModel(IApiClient api, ISessionStore sessionStore, ILocalizationService localization, INavigationService navigation)
    : BaseViewModel(sessionStore, localization)
{
    [ObservableProperty] private string _pin = string.Empty;
    [ObservableProperty] private string _mode = "login";
    private string? _pendingPin;

    public string PinTitle => Mode switch
    {
        "create" => "Create PIN",
        "confirm" => "Create PIN",
        _ => "Enter PIN"
    };

    public string PinInstruction => Mode switch
    {
        "create" => "Please create your\n6-digit PIN",
        "confirm" => "Please confirm your\n6-digit PIN",
        _ => "Enter your 6-digit PIN to login"
    };

    public string PinHint => "You can login using the PIN and authenticate any account activity.";

    public string StepLabel => "STEP 3 OF 4";

    public int PinLength => Pin.Length;
    public bool CanSubmit => Pin.Length == 6;
    public bool ShowProgress => Mode is "create" or "confirm";

    partial void OnModeChanged(string value)
    {
        OnPropertyChanged(nameof(PinTitle));
        OnPropertyChanged(nameof(PinInstruction));
        OnPropertyChanged(nameof(ShowProgress));
    }

    partial void OnPinChanged(string value)
    {
        OnPropertyChanged(nameof(PinLength));
        OnPropertyChanged(nameof(CanSubmit));
        SubmitCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand(CanExecute = nameof(CanSubmit))]
    private async Task SubmitAsync()
    {
        await RunSafeAsync(async () =>
        {
            if (Mode == "create")
            {
                _pendingPin = Pin;
                Pin = string.Empty;
                Mode = "confirm";
                return;
            }

            if (Mode == "confirm")
            {
                if (Pin != _pendingPin)
                {
                    ErrorMessage = "PINs do not match. Please try again.";
                    Pin = string.Empty;
                    Mode = "create";
                    _pendingPin = null;
                    return;
                }

                var prefix = await SessionStore.GetFlowTypeAsync() == "migration" ? "migration" : "registration";
                await api.PostFlowAsync($"{prefix}/set-pin", new { pin = Pin });
                await api.PostFlowAsync($"{prefix}/confirm-pin", new { pin = Pin });
                await navigation.GoToAsync("biometric");
                return;
            }

            if (Mode == "login")
            {
                await api.PostFlowAsync("auth/login/verify-pin", new { pin = Pin });
                await navigation.GoToAsync("//welcome/dashboard");
            }
        });
    }
}

public partial class DashboardViewModel(IApiClient api, ISessionStore sessionStore, ILocalizationService localization, INavigationService navigation)
    : BaseViewModel(sessionStore, localization)
{
    [ObservableProperty] private string _greeting = string.Empty;
    public ObservableCollection<Models.PromotionModel> Promotions { get; } = [];

    [RelayCommand]
    private async Task LoadAsync()
    {
        await RunSafeAsync(async () =>
        {
            try
            {
                var dashboard = await api.GetAsync<Models.DashboardResponseModel>($"dashboard?lang={Localization.CurrentLanguage}");
                Greeting = dashboard.Greeting;
                Promotions.Clear();
                foreach (var p in dashboard.Promotions)
                    Promotions.Add(p);
            }
            catch (ApiException)
            {
                var name = await SessionStore.GetCustomerNameAsync();
                Greeting = $"Hello, {name ?? "User"}";
            }
            catch (HttpRequestException)
            {
                var name = await SessionStore.GetCustomerNameAsync();
                Greeting = $"Hello, {name ?? "User"}";
            }
        });
    }

    [RelayCommand]
    private async Task GoProfileAsync()
    {
        await RunSafeAsync(async () => await navigation.GoToAsync("profile"));
    }
}

public partial class ProfileViewModel(IApiClient api, ISessionStore sessionStore, ILocalizationService localization, INavigationService navigation)
    : BaseViewModel(sessionStore, localization)
{
    [ObservableProperty] private string _customerName = string.Empty;
    [ObservableProperty] private string _email = string.Empty;
    [ObservableProperty] private string _mobileNumber = string.Empty;
    [ObservableProperty] private string _editName = string.Empty;
    [ObservableProperty] private string _editEmail = string.Empty;
    [ObservableProperty] private string _editMobile = string.Empty;

    [RelayCommand]
    private async Task LoadAsync()
    {
        await RunSafeAsync(async () =>
        {
            try
            {
                var profile = await api.GetAsync<Models.ProfileResponseModel>("profile");
                CustomerName = profile.CustomerName;
                Email = profile.Email;
                MobileNumber = profile.MobileNumber;
            }
            catch (ApiException)
            {
                CustomerName = await SessionStore.GetCustomerNameAsync() ?? "User";
                Email = await SessionStore.GetEmailAsync() ?? "";
                MobileNumber = await SessionStore.GetMobileAsync() ?? "";
            }
            catch (HttpRequestException)
            {
                CustomerName = await SessionStore.GetCustomerNameAsync() ?? "User";
                Email = await SessionStore.GetEmailAsync() ?? "";
                MobileNumber = await SessionStore.GetMobileAsync() ?? "";
            }
        });
    }

    public async Task SaveProfileAsync(string? newName, string? newEmail, string? newMobile)
    {
        await RunSafeAsync(async () =>
        {
            var token = await SessionStore.GetSessionTokenAsync() ?? string.Empty;
            var body = new
            {
                customerName = newName,
                email = newEmail,
                mobileNumber = newMobile
            };
            await api.PutFlowAsync("profile/update", body, token);

            if (newName != null)
            {
                CustomerName = newName;
                await SessionStore.SetCustomerNameAsync(newName);
            }
            if (newEmail != null) Email = newEmail;
            if (newMobile != null) MobileNumber = newMobile;
        });
    }

    [RelayCommand]
    private async Task ChangePinAsync()
    {
        await RunSafeAsync(async () => await navigation.GoToAsync("change-pin"));
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        await RunSafeAsync(async () =>
        {
            try
            {
                await api.PostAsync("auth/logout", new { }, await SessionStore.GetSessionTokenAsync() ?? string.Empty);
            }
            catch { }
            await SessionStore.ClearAsync();
            await navigation.GoToAsync("//welcome");
        });
    }
}
