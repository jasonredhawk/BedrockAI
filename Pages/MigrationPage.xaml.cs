using BedrockAI.Services.Auth;
using BedrockAI.Services.Migrations;
using BedrockAI.Services.Notification;

namespace BedrockAI.Pages;

public partial class MigrationPage : ContentPage
{
    private readonly IMigrationService _migrationService;
    private readonly IAuthSessionService _authSessionService;
    private readonly INotificationService _notificationService;

    public MigrationPage()
    {
        InitializeComponent();
        _migrationService = AppServices.Provider.GetRequiredService<IMigrationService>();
        _authSessionService = AppServices.Provider.GetRequiredService<IAuthSessionService>();
        _notificationService = AppServices.Provider.GetRequiredService<INotificationService>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadMigrationsAsync();
    }

    private async Task LoadMigrationsAsync()
    {
        MigrationCollection.ItemsSource = await _migrationService.GetAllMigrationsAsync();
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        var name = await DisplayPromptAsync("New Migration", "Name");
        if (string.IsNullOrWhiteSpace(name)) return;
        var description = await DisplayPromptAsync("New Migration", "Description");
        var version = await DisplayPromptAsync("New Migration", "Version");
        var sql = await DisplayPromptAsync("New Migration", "SQL Script");

        if (string.IsNullOrWhiteSpace(sql)) return;

        await _migrationService.CreateMigrationAsync(name, description ?? string.Empty, version ?? "1.0", sql);
        await _notificationService.ShowSuccessAsync("Migration added.");
        await LoadMigrationsAsync();
    }

    private async void OnExecuteClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is int migrationId)
        {
            var userId = _authSessionService.CurrentUserId ?? "system";
            var success = await _migrationService.ExecuteMigrationAsync(migrationId, userId);
            await _notificationService.ShowInfoAsync(success ? "Migration executed." : "Migration failed.");
            await LoadMigrationsAsync();
        }
    }
}

