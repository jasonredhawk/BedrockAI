using BedrockAI.Services.Auth;
using BedrockAI.Services.FeatureFlag;
using BedrockAI.Services.Notification;
using BedrockAI.Services.Tenant;
using Microsoft.Extensions.DependencyInjection;

namespace BedrockAI.Pages;

public partial class MainPage : ContentPage
{
    private readonly IAuthSessionService _authSessionService;
    private readonly ITenantService _tenantService;
    private readonly IFeatureFlagService _featureFlagService;
    private readonly INotificationService _notificationService;

    public MainPage()
    {
        InitializeComponent();
        _authSessionService = AppServices.Provider.GetRequiredService<IAuthSessionService>();
        _tenantService = AppServices.Provider.GetRequiredService<ITenantService>();
        _featureFlagService = AppServices.Provider.GetRequiredService<IFeatureFlagService>();
        _notificationService = AppServices.Provider.GetRequiredService<INotificationService>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        var user = await _authSessionService.GetCurrentUserAsync();
        if (user == null)
        {
            UserLabel.Text = "Not signed in";
            TenantLabel.Text = "No active organization";
            StatusLabel.Text = "Sign in to access features.";
            LoginButton.IsVisible = true;
            SelectTenantButton.IsVisible = false;
            FeatureHeader.IsVisible = false;
            FeatureCollection.IsVisible = false;
            return;
        }

        LoginButton.IsVisible = false;
        SelectTenantButton.IsVisible = true;

        UserLabel.Text = $"{user.FirstName} {user.LastName}".Trim();
        if (string.IsNullOrWhiteSpace(UserLabel.Text))
        {
            UserLabel.Text = user.Email ?? "Signed in";
        }

        var tenant = await _tenantService.GetCurrentTenantAsync();
        if (tenant == null)
        {
            TenantLabel.Text = "No active organization";
            StatusLabel.Text = "Select an organization to continue.";
        }
        else
        {
            TenantLabel.Text = $"Organization: {tenant.Name}";
            StatusLabel.Text = "Ready.";
        }

        var flags = await _featureFlagService.GetAllFlagsAsync();
        FeatureCollection.ItemsSource = flags;
        FeatureHeader.IsVisible = flags.Any();
        FeatureCollection.IsVisible = flags.Any();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//auth/login");
    }

    private async void OnSelectTenantClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//tenants/tenant-list");
    }

    private async void OnChatClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//chatgpt/chat");
    }

    private async void OnDocumentsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//documents/document-library");
    }

    private async void OnChartsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//charts/charts-list");
    }

    private async void OnUsersClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//users-roles/users");
    }

    private async void OnRolesClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//users-roles/roles");
    }

    private async void OnAdminClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//admin/feature-flags");
    }
}
