using System.Net.Http.Headers;
using System.Text.Json;
using BedrockAI.Services.ApiConfiguration;
using Microsoft.AspNetCore.Identity;
using Microsoft.Maui.Authentication;

namespace BedrockAI.Services.Auth;

public interface IExternalAuthService
{
    Task<SignInResult> SignInWithGoogleAsync();
    Task<SignInResult> SignInWithFacebookAsync();
}

public class ExternalAuthService : IExternalAuthService
{
    private readonly IApiConfigurationService _apiConfigurationService;
    private readonly IIdentityService _identityService;
    private readonly HttpClient _httpClient;

    private static readonly Uri DefaultCallbackUri = new("bedrockai://auth");

    public ExternalAuthService(
        IApiConfigurationService apiConfigurationService,
        IIdentityService identityService,
        HttpClient httpClient)
    {
        _apiConfigurationService = apiConfigurationService;
        _identityService = identityService;
        _httpClient = httpClient;
    }

    public Task<SignInResult> SignInWithGoogleAsync()
        => SignInWithProviderAsync(
            "GoogleAuth",
            "https://accounts.google.com/o/oauth2/v2/auth",
            "https://oauth2.googleapis.com/token",
            "https://www.googleapis.com/oauth2/v2/userinfo",
            "google");

    public Task<SignInResult> SignInWithFacebookAsync()
        => SignInWithProviderAsync(
            "FacebookAuth",
            "https://www.facebook.com/v20.0/dialog/oauth",
            "https://graph.facebook.com/v20.0/oauth/access_token",
            "https://graph.facebook.com/me?fields=id,name,email",
            "facebook");

    private async Task<SignInResult> SignInWithProviderAsync(
        string configName,
        string authorizeEndpoint,
        string tokenEndpoint,
        string userInfoEndpoint,
        string provider)
    {
        var config = await _apiConfigurationService.GetConfigurationAsync(configName);
        if (!config.TryGetValue("ClientId", out var clientId) || string.IsNullOrWhiteSpace(clientId))
        {
            return SignInResult.Failed;
        }

        config.TryGetValue("ClientSecret", out var clientSecret);
        config.TryGetValue("RedirectUri", out var redirectUriValue);
        var redirectUri = !string.IsNullOrWhiteSpace(redirectUriValue) ? new Uri(redirectUriValue) : DefaultCallbackUri;

        var authUrl = $"{authorizeEndpoint}?client_id={Uri.EscapeDataString(clientId)}" +
                      $"&redirect_uri={Uri.EscapeDataString(redirectUri.ToString())}" +
                      $"&response_type=code&scope={Uri.EscapeDataString("email profile")}";

        var authResult = await WebAuthenticator.AuthenticateAsync(
            new WebAuthenticatorOptions
            {
                Url = new Uri(authUrl),
                CallbackUrl = redirectUri,
                PrefersEphemeralWebBrowserSession = true
            });

        if (!authResult.Properties.TryGetValue("code", out var code))
        {
            return SignInResult.Failed;
        }

        var tokenRequest = new Dictionary<string, string?>
        {
            { "code", code },
            { "client_id", clientId },
            { "client_secret", clientSecret },
            { "redirect_uri", redirectUri.ToString() },
            { "grant_type", "authorization_code" }
        };

        var tokenResponse = await _httpClient.PostAsync(tokenEndpoint, new FormUrlEncodedContent(tokenRequest!));
        if (!tokenResponse.IsSuccessStatusCode)
        {
            return SignInResult.Failed;
        }

        var tokenJson = await tokenResponse.Content.ReadAsStringAsync();
        using var tokenDoc = JsonDocument.Parse(tokenJson);
        var accessToken = tokenDoc.RootElement.GetProperty("access_token").GetString();
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            return SignInResult.Failed;
        }

        var userInfoRequest = new HttpRequestMessage(HttpMethod.Get, userInfoEndpoint);
        userInfoRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        var userInfoResponse = await _httpClient.SendAsync(userInfoRequest);
        if (!userInfoResponse.IsSuccessStatusCode)
        {
            return SignInResult.Failed;
        }

        var userInfoJson = await userInfoResponse.Content.ReadAsStringAsync();
        using var userDoc = JsonDocument.Parse(userInfoJson);
        var providerKey = userDoc.RootElement.GetProperty("id").GetString() ?? string.Empty;
        var name = userDoc.RootElement.TryGetProperty("name", out var nameProp) ? nameProp.GetString() : null;
        var email = userDoc.RootElement.TryGetProperty("email", out var emailProp) ? emailProp.GetString() : null;

        return await _identityService.ExternalLoginSignInAsync(new ExternalLoginData
        {
            Provider = provider,
            ProviderKey = providerKey,
            Email = email,
            Name = name
        }, isPersistent: true);
    }
}
