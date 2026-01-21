using BedrockAI.Services.Auth;
using BedrockAI.Services.Notification;
using BedrockAI.Services.Tenant;

namespace BedrockAI.Pages;

public partial class TenantCreatePage : ContentPage
{
    private readonly ITenantService _tenantService;
    private readonly IAuthSessionService _authSessionService;
    private readonly INotificationService _notificationService;

    public TenantCreatePage()
    {
        InitializeComponent();
        _tenantService = AppServices.Provider.GetRequiredService<ITenantService>();
        _authSessionService = AppServices.Provider.GetRequiredService<IAuthSessionService>();
        _notificationService = AppServices.Provider.GetRequiredService<INotificationService>();
    }

    private async void OnCreateClicked(object sender, EventArgs e)
    {
        var name = NameEntry.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(name))
        {
            await _notificationService.ShowErrorAsync("Name is required.");
            return;
        }

        if (_authSessionService.CurrentUserId is null)
        {
            await Shell.Current.GoToAsync("//auth/login");
            return;
        }

        var tenant = await _tenantService.CreateTenantAsync(
            name,
            DescriptionEntry.Text?.Trim(),
            DomainEntry.Text?.Trim(),
            _authSessionService.CurrentUserId);

        if (tenant != null)
        {
            await _notificationService.ShowSuccessAsync("Organization created.");
            await Shell.Current.GoToAsync("//tenants/tenant-list");
        }
    }
}

