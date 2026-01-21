using BedrockAI.Services.Auth;
using BedrockAI.Services.Notification;
using BedrockAI.Services.Tenant;

namespace BedrockAI.Pages;

public partial class TenantListPage : ContentPage
{
    private readonly ITenantService _tenantService;
    private readonly IAuthSessionService _authSessionService;
    private readonly INotificationService _notificationService;

    public TenantListPage()
    {
        InitializeComponent();
        _tenantService = AppServices.Provider.GetRequiredService<ITenantService>();
        _authSessionService = AppServices.Provider.GetRequiredService<IAuthSessionService>();
        _notificationService = AppServices.Provider.GetRequiredService<INotificationService>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_authSessionService.CurrentUserId is null)
        {
            await Shell.Current.GoToAsync("//auth/login");
            return;
        }

        var tenants = await _tenantService.GetUserTenantsAsync(_authSessionService.CurrentUserId);
        TenantCollection.ItemsSource = tenants;
    }

    private async void OnTenantSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is BedrockAI.Data.Models.Tenant tenant)
        {
            var updated = await _tenantService.SetCurrentTenantAsync(tenant.Id);
            if (updated)
            {
                await _notificationService.ShowSuccessAsync($"Active tenant: {tenant.Name}");
            }
        }

        TenantCollection.SelectedItem = null;
    }

    private async void OnCreateClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//tenants/tenant-create");
    }
}

