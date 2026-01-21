using BedrockAI.Services.Auth;
using BedrockAI.Services.Notification;

namespace BedrockAI.Pages;

public partial class PermissionListPage : ContentPage
{
    private readonly IPermissionService _permissionService;
    private readonly INotificationService _notificationService;

    public PermissionListPage()
    {
        InitializeComponent();
        _permissionService = AppServices.Provider.GetRequiredService<IPermissionService>();
        _notificationService = AppServices.Provider.GetRequiredService<INotificationService>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadPermissionsAsync();
    }

    private async Task LoadPermissionsAsync()
    {
        var permissions = await _permissionService.GetAllPermissionsAsync();
        PermissionCollection.ItemsSource = permissions;
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        var name = await DisplayPromptAsync("Create Permission", "Permission name (e.g., Users.View)");
        if (string.IsNullOrWhiteSpace(name)) return;

        var description = await DisplayPromptAsync("Create Permission", "Description");
        var category = await DisplayPromptAsync("Create Permission", "Category");

        await _permissionService.CreatePermissionAsync(name, description, category);
        await _notificationService.ShowSuccessAsync("Permission created.");
        await LoadPermissionsAsync();
    }
}

