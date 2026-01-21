using BedrockAI.Data.Models;
using BedrockAI.Services.Auth;
using BedrockAI.Services.Notification;
using BedrockAI.Services.RoleManagement;

namespace BedrockAI.Pages;

public partial class RoleListPage : ContentPage
{
    private readonly IRoleService _roleService;
    private readonly IAuthSessionService _authSessionService;
    private readonly INotificationService _notificationService;

    public RoleListPage()
    {
        InitializeComponent();
        _roleService = AppServices.Provider.GetRequiredService<IRoleService>();
        _authSessionService = AppServices.Provider.GetRequiredService<IAuthSessionService>();
        _notificationService = AppServices.Provider.GetRequiredService<INotificationService>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadRolesAsync();
    }

    private async Task LoadRolesAsync()
    {
        var roles = await _roleService.GetRolesAsync(_authSessionService.CurrentTenantId);
        RoleCollection.ItemsSource = roles;
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        var name = await DisplayPromptAsync("Create Role", "Role name");
        if (string.IsNullOrWhiteSpace(name)) return;

        var description = await DisplayPromptAsync("Create Role", "Description");

        var role = new ApplicationRole
        {
            Name = name,
            NormalizedName = name.ToUpperInvariant(),
            Description = description,
            TenantId = _authSessionService.CurrentTenantId
        };

        var result = await _roleService.CreateRoleAsync(role);
        if (result.Succeeded)
        {
            await _notificationService.ShowSuccessAsync("Role created.");
            await LoadRolesAsync();
        }
        else
        {
            await _notificationService.ShowErrorAsync("Failed to create role.");
        }
    }
}

