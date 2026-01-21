using BedrockAI.Data.Models;
using BedrockAI.Services.Auth;
using BedrockAI.Services.Notification;
using BedrockAI.Services.UserManagement;

namespace BedrockAI.Pages;

public partial class UserListPage : ContentPage
{
    private readonly IUserService _userService;
    private readonly IAuthSessionService _authSessionService;
    private readonly INotificationService _notificationService;

    public UserListPage()
    {
        InitializeComponent();
        _userService = AppServices.Provider.GetRequiredService<IUserService>();
        _authSessionService = AppServices.Provider.GetRequiredService<IAuthSessionService>();
        _notificationService = AppServices.Provider.GetRequiredService<INotificationService>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadUsersAsync();
    }

    private async Task LoadUsersAsync()
    {
        if (_authSessionService.CurrentTenantId is null || _authSessionService.CurrentUserId is null)
        {
            await _notificationService.ShowWarningAsync("Select a tenant first.");
            return;
        }

        var users = await _userService.GetUsersAsync(_authSessionService.CurrentTenantId.Value);
        UserCollection.ItemsSource = users;
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        if (_authSessionService.CurrentTenantId is null)
        {
            await _notificationService.ShowWarningAsync("Select a tenant first.");
            return;
        }

        var email = await DisplayPromptAsync("Create User", "Email");
        if (string.IsNullOrWhiteSpace(email)) return;
        var password = await DisplayPromptAsync("Create User", "Password", "OK", "Cancel", "Password", keyboard: Keyboard.Text);
        if (string.IsNullOrWhiteSpace(password)) return;

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userService.CreateUserAsync(user, password, _authSessionService.CurrentTenantId.Value);
        if (result.Succeeded)
        {
            await _notificationService.ShowSuccessAsync("User created.");
            await LoadUsersAsync();
        }
        else
        {
            await _notificationService.ShowErrorAsync("Failed to create user.");
        }
    }
}

