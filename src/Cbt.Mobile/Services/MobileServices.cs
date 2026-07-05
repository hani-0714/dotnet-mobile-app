using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Cbt.Mobile.Models;

namespace Cbt.Mobile.Services;

public interface IApiClient
{
    Task<FlowResponseModel> PostFlowAsync(string path, object? body = null, string? sessionToken = null, CancellationToken ct = default);
    Task<FlowResponseModel> PutFlowAsync(string path, object body, string sessionToken, CancellationToken ct = default);
    Task<T> GetAsync<T>(string path, string? sessionToken = null, CancellationToken ct = default);
    Task PostAsync(string path, object body, string sessionToken, CancellationToken ct = default);
}

public sealed class ApiClient(HttpClient httpClient, ISessionStore sessionStore) : IApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Task<FlowResponseModel> PostFlowAsync(string path, object? body = null, string? sessionToken = null, CancellationToken ct = default)
        => SendFlowAsync(HttpMethod.Post, path, body, sessionToken, ct);

    public Task<FlowResponseModel> PutFlowAsync(string path, object body, string sessionToken, CancellationToken ct = default)
        => SendFlowAsync(HttpMethod.Put, path, body, sessionToken, ct);

    public async Task<T> GetAsync<T>(string path, string? sessionToken = null, CancellationToken ct = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"api/v1/{path.TrimStart('/')}");
        AddSessionHeader(request, sessionToken ?? await sessionStore.GetSessionTokenAsync());
        using var response = await httpClient.SendAsync(request, ct);
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<T>(JsonOptions, ct))!;
    }

    public async Task PostAsync(string path, object body, string sessionToken, CancellationToken ct = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, $"api/v1/{path.TrimStart('/')}")
        {
            Content = JsonContent.Create(body)
        };
        AddSessionHeader(request, sessionToken);
        using var response = await httpClient.SendAsync(request, ct);
        await EnsureSuccessAsync(response);
    }

    private async Task<FlowResponseModel> SendFlowAsync(HttpMethod method, string path, object? body, string? sessionToken, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(method, $"api/v1/{path.TrimStart('/')}");
        if (body is not null)
            request.Content = JsonContent.Create(body);
        AddSessionHeader(request, sessionToken ?? await sessionStore.GetSessionTokenAsync());
        using var response = await httpClient.SendAsync(request, ct);
        await EnsureSuccessAsync(response);
        var model = (await response.Content.ReadFromJsonAsync<FlowResponseModel>(JsonOptions, ct))!;
        if (!string.IsNullOrEmpty(model.SessionToken))
            await sessionStore.SetSessionTokenAsync(model.SessionToken);
        if (model.MaskedPhone != null || model.MaskedEmail != null || model.ResendAvailableInSeconds != null || model.DevOtpCode != null)
        {
            await sessionStore.ClearOtpContextAsync();
            await sessionStore.SetOtpContextAsync(model.MaskedPhone, model.MaskedEmail, model.ResendAvailableInSeconds, model.DevOtpCode);
        }
        return model;
    }

    private static void AddSessionHeader(HttpRequestMessage request, string? token)
    {
        if (!string.IsNullOrEmpty(token))
            request.Headers.Add("X-Session-Token", token);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetailsModel>();
        throw new ApiException(problem?.Title ?? "API_ERROR", problem?.Detail ?? response.ReasonPhrase ?? "Request failed", (int)response.StatusCode);
    }
}

public sealed class ApiException(string code, string message, int statusCode) : Exception(message)
{
    public string Code { get; } = code;
    public int StatusCode { get; } = statusCode;
}

public interface ISessionStore
{
    Task<string?> GetSessionTokenAsync();
    Task SetSessionTokenAsync(string token);
    Task ClearAsync();
    Task<bool> GetBiometricEnabledAsync();
    Task SetBiometricEnabledAsync(bool enabled);
    Task<string?> GetFlowTypeAsync();
    Task SetFlowTypeAsync(string flowType);
    Task SetOtpContextAsync(string? maskedPhone, string? maskedEmail, int? resendSeconds, string? devOtp);
    Task<(string? MaskedPhone, string? MaskedEmail, int ResendSeconds, string? DevOtp)> GetOtpContextAsync();
    Task ClearOtpContextAsync();
    Task<string?> GetCustomerNameAsync();
    Task SetCustomerNameAsync(string name);
    Task<string?> GetEmailAsync();
    Task SetEmailAsync(string email);
    Task<string?> GetMobileAsync();
    Task SetMobileAsync(string mobile);
}

public sealed class SessionStore : ISessionStore
{
    private static readonly string[] AllKeys =
    [
        "session_token", "flow_type", "biometric_enabled",
        "otp_masked_phone", "otp_masked_email", "otp_resend", "otp_dev_code",
        "customer_name", "customer_email", "customer_mobile"
    ];

    public Task<string?> GetSessionTokenAsync() => SecureStorage.Default.GetAsync("session_token");
    public Task SetSessionTokenAsync(string token) => SecureStorage.Default.SetAsync("session_token", token);

    public Task ClearAsync()
    {
        foreach (var key in AllKeys)
            SecureStorage.Default.Remove(key);
        return Task.CompletedTask;
    }

    public async Task<bool> GetBiometricEnabledAsync() =>
        bool.TryParse(await SecureStorage.Default.GetAsync("biometric_enabled"), out var v) && v;
    public Task SetBiometricEnabledAsync(bool enabled) =>
        SecureStorage.Default.SetAsync("biometric_enabled", enabled.ToString());
    public Task<string?> GetFlowTypeAsync() => SecureStorage.Default.GetAsync("flow_type");
    public Task SetFlowTypeAsync(string flowType) => SecureStorage.Default.SetAsync("flow_type", flowType);

    public async Task SetOtpContextAsync(string? maskedPhone, string? maskedEmail, int? resendSeconds, string? devOtp)
    {
        if (maskedPhone is not null) await SecureStorage.Default.SetAsync("otp_masked_phone", maskedPhone);
        if (maskedEmail is not null) await SecureStorage.Default.SetAsync("otp_masked_email", maskedEmail);
        if (resendSeconds is not null) await SecureStorage.Default.SetAsync("otp_resend", resendSeconds.Value.ToString());
        if (devOtp is not null) await SecureStorage.Default.SetAsync("otp_dev_code", devOtp);
    }

    public async Task<(string? MaskedPhone, string? MaskedEmail, int ResendSeconds, string? DevOtp)> GetOtpContextAsync()
    {
        var phone = await SecureStorage.Default.GetAsync("otp_masked_phone");
        var email = await SecureStorage.Default.GetAsync("otp_masked_email");
        var resend = int.TryParse(await SecureStorage.Default.GetAsync("otp_resend"), out var s) ? s : 0;
        var devOtp = await SecureStorage.Default.GetAsync("otp_dev_code");
        return (phone, email, resend, devOtp);
    }

    public Task ClearOtpContextAsync()
    {
        SecureStorage.Default.Remove("otp_masked_phone");
        SecureStorage.Default.Remove("otp_masked_email");
        SecureStorage.Default.Remove("otp_resend");
        SecureStorage.Default.Remove("otp_dev_code");
        return Task.CompletedTask;
    }

    public Task<string?> GetCustomerNameAsync() => SecureStorage.Default.GetAsync("customer_name");
    public Task SetCustomerNameAsync(string name) => SecureStorage.Default.SetAsync("customer_name", name);
    public Task<string?> GetEmailAsync() => SecureStorage.Default.GetAsync("customer_email");
    public Task SetEmailAsync(string email) => SecureStorage.Default.SetAsync("customer_email", email);
    public Task<string?> GetMobileAsync() => SecureStorage.Default.GetAsync("customer_mobile");
    public Task SetMobileAsync(string mobile) => SecureStorage.Default.SetAsync("customer_mobile", mobile);
}

public interface IBiometricService
{
    Task<bool> IsAvailableAsync();
    Task<bool> AuthenticateAsync(string reason);
}

public sealed class BiometricService : IBiometricService
{
    public Task<bool> IsAvailableAsync() => Task.FromResult(false);
    public Task<bool> AuthenticateAsync(string reason) => Task.FromResult(false);
}

public interface ILocalizationService
{
    string CurrentLanguage { get; }
    event EventHandler? LanguageChanged;
    void ToggleLanguage();
    void SetLanguage(string languageCode);
    string T(string en, string ms);
}

public sealed class LocalizationService : ILocalizationService
{
    public string CurrentLanguage { get; private set; } = "en";
    public event EventHandler? LanguageChanged;

    public void ToggleLanguage()
    {
        SetLanguage(CurrentLanguage == "en" ? "ms" : "en");
    }

    public void SetLanguage(string languageCode)
    {
        if (CurrentLanguage == languageCode) return;
        CurrentLanguage = languageCode;
        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }

    public string T(string en, string ms) => CurrentLanguage == "ms" ? ms : en;
}
