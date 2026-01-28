using BedrockAI.Data;
using BedrockAI.Data.Models;
using BedrockAI.Services.Auth;
using BedrockAI.Services.Notification;
using BedrockAI.Services.Tenant;
using BedrockAI.Services.UserManagement;
using Microsoft.EntityFrameworkCore;

namespace BedrockAI.Pages;

public partial class LoginPage : ContentPage
{
    private readonly IIdentityService _identityService;
    private readonly IUserService _userService;
    private readonly ITenantService _tenantService;
    private readonly ApplicationDbContext _dbContext;
    private readonly INotificationService _notificationService;
    private readonly IExternalAuthService _externalAuthService;

    public LoginPage()
    {
        InitializeComponent();
        _identityService = AppServices.Provider.GetRequiredService<IIdentityService>();
        _userService = AppServices.Provider.GetRequiredService<IUserService>();
        _tenantService = AppServices.Provider.GetRequiredService<ITenantService>();
        _dbContext = AppServices.Provider.GetRequiredService<ApplicationDbContext>();
        _notificationService = AppServices.Provider.GetRequiredService<INotificationService>();
        _externalAuthService = AppServices.Provider.GetRequiredService<IExternalAuthService>();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        var email = EmailEntry.Text?.Trim() ?? string.Empty;
        var password = PasswordEntry.Text ?? string.Empty;

        var result = await _identityService.SignInAsync(email, password, RememberCheckBox.IsChecked);
        if (result.Succeeded)
        {
            await _notificationService.ShowSuccessAsync("Welcome back.");
            await Shell.Current.GoToAsync("//home");
            return;
        }

        if (result.IsLockedOut)
        {
            await _notificationService.ShowErrorAsync("Account is locked. Try again later.");
        }
        else if (result.IsNotAllowed)
        {
            await _notificationService.ShowErrorAsync("Account is inactive.");
        }
        else
        {
            await _notificationService.ShowErrorAsync("Login failed. Check your email and password.");
        }
    }

    private async void OnCreateAccountClicked(object sender, EventArgs e)
    {
        var email = await DisplayPromptAsync("Create Account", "Email");
        if (string.IsNullOrWhiteSpace(email)) return;

        var password = await DisplayPromptAsync("Create Account", "Password", "OK", "Cancel", "Password", maxLength: 100, keyboard: Keyboard.Text, initialValue: "");
        if (string.IsNullOrWhiteSpace(password)) return;

        var firstName = await DisplayPromptAsync("Create Account", "First name");
        var lastName = await DisplayPromptAsync("Create Account", "Last name");

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var defaultTenant = await _dbContext.Tenants.FirstOrDefaultAsync(t => t.Name == "Default Organization");
        if (defaultTenant == null)
        {
            await _notificationService.ShowErrorAsync("Default tenant not found.");
            return;
        }

        var result = await _userService.CreateUserAsync(user, password, defaultTenant.Id);
        if (result.Succeeded)
        {
            await _tenantService.SetCurrentTenantAsync(defaultTenant.Id);
            await _notificationService.ShowSuccessAsync("Account created. Please log in.");
        }
        else
        {
            await _notificationService.ShowErrorAsync("Failed to create account.");
        }
    }

    private async void OnGoogleClicked(object sender, EventArgs e)
    {
        var result = await _externalAuthService.SignInWithGoogleAsync();
        if (result.Succeeded)
        {
            await Shell.Current.GoToAsync("//home");
        }
        else
        {
            await _notificationService.ShowErrorAsync("Google sign-in failed.");
        }
    }

    private async void OnFacebookClicked(object sender, EventArgs e)
    {
        var result = await _externalAuthService.SignInWithFacebookAsync();
        if (result.Succeeded)
        {
            await Shell.Current.GoToAsync("//home");
        }
        else
        {
            await _notificationService.ShowErrorAsync("Facebook sign-in failed.");
        }
    }
}

