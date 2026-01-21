using BedrockAI.Services.ApiConfiguration;
using BedrockAI.Services.Auth;
using BedrockAI.Services.Notification;
using Microsoft.Extensions.DependencyInjection;

namespace BedrockAI.Pages;

public partial class ApiConfigurationPage : ContentPage
{
    private readonly IApiConfigurationService _apiConfigurationService;
    private readonly IAuthSessionService _authSessionService;
    private readonly INotificationService _notificationService;

    public ApiConfigurationPage()
    {
        InitializeComponent();
        _apiConfigurationService = AppServices.Provider.GetRequiredService<IApiConfigurationService>();
        _authSessionService = AppServices.Provider.GetRequiredService<IAuthSessionService>();
        _notificationService = AppServices.Provider.GetRequiredService<INotificationService>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadConfigurationsAsync();
    }

    private async Task LoadConfigurationsAsync()
    {
        var chatGptConfig = await _apiConfigurationService.GetConfigurationAsync("ChatGPT");
        ChatGptApiKeyEntry.Text = chatGptConfig.TryGetValue("ApiKey", out var chatKey) ? chatKey : string.Empty;
        ChatGptModelEntry.Text = chatGptConfig.TryGetValue("PreferredModel", out var model) ? model : string.Empty;

        var pineconeConfig = await _apiConfigurationService.GetConfigurationAsync("Pinecone");
        PineconeApiKeyEntry.Text = pineconeConfig.TryGetValue("ApiKey", out var pineKey) ? pineKey : string.Empty;
        PineconeRegionEntry.Text = pineconeConfig.TryGetValue("Region", out var region) ? region : string.Empty;

        var googleConfig = await _apiConfigurationService.GetConfigurationAsync("GoogleAuth");
        GoogleClientIdEntry.Text = googleConfig.TryGetValue("ClientId", out var googleId) ? googleId : string.Empty;
        GoogleClientSecretEntry.Text = googleConfig.TryGetValue("ClientSecret", out var googleSecret) ? googleSecret : string.Empty;
        GoogleRedirectUriEntry.Text = googleConfig.TryGetValue("RedirectUri", out var googleRedirect) ? googleRedirect : string.Empty;

        var facebookConfig = await _apiConfigurationService.GetConfigurationAsync("FacebookAuth");
        FacebookClientIdEntry.Text = facebookConfig.TryGetValue("ClientId", out var fbId) ? fbId : string.Empty;
        FacebookClientSecretEntry.Text = facebookConfig.TryGetValue("ClientSecret", out var fbSecret) ? fbSecret : string.Empty;
        FacebookRedirectUriEntry.Text = facebookConfig.TryGetValue("RedirectUri", out var fbRedirect) ? fbRedirect : string.Empty;

        var stripeConfig = await _apiConfigurationService.GetConfigurationAsync("Stripe");
        StripeSecretKeyEntry.Text = stripeConfig.TryGetValue("SecretKey", out var stripeSecret) ? stripeSecret : string.Empty;
        StripePublishableKeyEntry.Text = stripeConfig.TryGetValue("PublishableKey", out var stripePublishable) ? stripePublishable : string.Empty;
    }

    private async Task<string?> RequireUserIdAsync()
    {
        if (string.IsNullOrEmpty(_authSessionService.CurrentUserId))
        {
            await _notificationService.ShowErrorAsync("Please sign in as an administrator.");
            return null;
        }

        return _authSessionService.CurrentUserId;
    }

    private async void OnSaveChatGptClicked(object sender, EventArgs e)
    {
        var userId = await RequireUserIdAsync();
        if (userId == null) return;

        var config = new Dictionary<string, string>
        {
            ["ApiKey"] = ChatGptApiKeyEntry.Text?.Trim() ?? string.Empty,
            ["PreferredModel"] = ChatGptModelEntry.Text?.Trim() ?? string.Empty
        };

        await _apiConfigurationService.SaveConfigurationAsync("ChatGPT", config, userId);
        await _notificationService.ShowSuccessAsync("ChatGPT settings saved.");
    }

    private async void OnSavePineconeClicked(object sender, EventArgs e)
    {
        var userId = await RequireUserIdAsync();
        if (userId == null) return;

        var config = new Dictionary<string, string>
        {
            ["ApiKey"] = PineconeApiKeyEntry.Text?.Trim() ?? string.Empty,
            ["Region"] = PineconeRegionEntry.Text?.Trim() ?? string.Empty
        };

        await _apiConfigurationService.SaveConfigurationAsync("Pinecone", config, userId);
        await _notificationService.ShowSuccessAsync("Pinecone settings saved.");
    }

    private async void OnSaveGoogleClicked(object sender, EventArgs e)
    {
        var userId = await RequireUserIdAsync();
        if (userId == null) return;

        var config = new Dictionary<string, string>
        {
            ["ClientId"] = GoogleClientIdEntry.Text?.Trim() ?? string.Empty,
            ["ClientSecret"] = GoogleClientSecretEntry.Text?.Trim() ?? string.Empty,
            ["RedirectUri"] = GoogleRedirectUriEntry.Text?.Trim() ?? string.Empty
        };

        await _apiConfigurationService.SaveConfigurationAsync("GoogleAuth", config, userId);
        await _notificationService.ShowSuccessAsync("Google OAuth settings saved.");
    }

    private async void OnSaveFacebookClicked(object sender, EventArgs e)
    {
        var userId = await RequireUserIdAsync();
        if (userId == null) return;

        var config = new Dictionary<string, string>
        {
            ["ClientId"] = FacebookClientIdEntry.Text?.Trim() ?? string.Empty,
            ["ClientSecret"] = FacebookClientSecretEntry.Text?.Trim() ?? string.Empty,
            ["RedirectUri"] = FacebookRedirectUriEntry.Text?.Trim() ?? string.Empty
        };

        await _apiConfigurationService.SaveConfigurationAsync("FacebookAuth", config, userId);
        await _notificationService.ShowSuccessAsync("Facebook OAuth settings saved.");
    }

    private async void OnSaveStripeClicked(object sender, EventArgs e)
    {
        var userId = await RequireUserIdAsync();
        if (userId == null) return;

        var config = new Dictionary<string, string>
        {
            ["SecretKey"] = StripeSecretKeyEntry.Text?.Trim() ?? string.Empty,
            ["PublishableKey"] = StripePublishableKeyEntry.Text?.Trim() ?? string.Empty
        };

        await _apiConfigurationService.SaveConfigurationAsync("Stripe", config, userId);
        await _notificationService.ShowSuccessAsync("Stripe settings saved.");
    }
}
