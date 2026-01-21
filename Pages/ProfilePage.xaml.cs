using BedrockAI.Services.Auth;
using BedrockAI.Services.Notification;
using Microsoft.AspNetCore.Identity;
using BedrockAI.Data.Models;

namespace BedrockAI.Pages;

public partial class ProfilePage : ContentPage
{
    private readonly IAuthSessionService _authSessionService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly INotificationService _notificationService;
    private ApplicationUser? _currentUser;

    public ProfilePage()
    {
        InitializeComponent();
        _authSessionService = AppServices.Provider.GetRequiredService<IAuthSessionService>();
        _userManager = AppServices.Provider.GetRequiredService<UserManager<ApplicationUser>>();
        _notificationService = AppServices.Provider.GetRequiredService<INotificationService>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _currentUser = await _authSessionService.GetCurrentUserAsync();
        if (_currentUser == null)
        {
            await _notificationService.ShowErrorAsync("Please log in.");
            await Shell.Current.GoToAsync("//auth/login");
            return;
        }

        EmailEntry.Text = _currentUser.Email;
        FirstNameEntry.Text = _currentUser.FirstName;
        LastNameEntry.Text = _currentUser.LastName;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (_currentUser == null)
        {
            return;
        }

        _currentUser.Email = EmailEntry.Text?.Trim();
        _currentUser.UserName = _currentUser.Email;
        _currentUser.FirstName = FirstNameEntry.Text?.Trim();
        _currentUser.LastName = LastNameEntry.Text?.Trim();

        var result = await _userManager.UpdateAsync(_currentUser);
        if (result.Succeeded)
        {
            await _notificationService.ShowSuccessAsync("Profile updated.");
        }
        else
        {
            await _notificationService.ShowErrorAsync("Failed to update profile.");
        }
    }
}

