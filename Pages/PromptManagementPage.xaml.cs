using BedrockAI.Data.Models;
using BedrockAI.Services.Auth;
using BedrockAI.Services.ChatGpt;
using BedrockAI.Services.Notification;

namespace BedrockAI.Pages;

public partial class PromptManagementPage : ContentPage
{
    private readonly IPromptService _promptService;
    private readonly IAuthSessionService _authSessionService;
    private readonly INotificationService _notificationService;

    public PromptManagementPage()
    {
        InitializeComponent();
        _promptService = AppServices.Provider.GetRequiredService<IPromptService>();
        _authSessionService = AppServices.Provider.GetRequiredService<IAuthSessionService>();
        _notificationService = AppServices.Provider.GetRequiredService<INotificationService>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadPromptsAsync();
    }

    private async Task LoadPromptsAsync()
    {
        PromptCollection.ItemsSource = await _promptService.GetAllPromptsAsync(_authSessionService.CurrentTenantId);
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        var name = await DisplayPromptAsync("New Prompt", "Name");
        if (string.IsNullOrWhiteSpace(name)) return;

        var text = await DisplayPromptAsync("New Prompt", "Prompt text");
        if (string.IsNullOrWhiteSpace(text)) return;

        var description = await DisplayPromptAsync("New Prompt", "Description");

        var prompt = new ChatGptPrompt
        {
            Name = name,
            Description = description,
            PromptText = text,
            PromptType = PromptType.Chat,
            IsSystemPrompt = false
        };

        await _promptService.CreatePromptAsync(prompt, _authSessionService.CurrentTenantId);
        await _notificationService.ShowSuccessAsync("Prompt added.");
        await LoadPromptsAsync();
    }
}

