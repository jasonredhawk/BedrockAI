using BedrockAI.Data.Models;
using BedrockAI.Services.Auth;
using BedrockAI.Services.ChatGpt;
using BedrockAI.Services.Notification;
using ChatMessage = BedrockAI.Services.ChatGpt.ChatMessage;

namespace BedrockAI.Pages;

public partial class ChatPage : ContentPage
{
    private readonly IChatGptService _chatGptService;
    private readonly IAuthSessionService _authSessionService;
    private readonly INotificationService _notificationService;
    private int? _conversationId;

    public ChatPage()
    {
        InitializeComponent();
        _chatGptService = AppServices.Provider.GetRequiredService<IChatGptService>();
        _authSessionService = AppServices.Provider.GetRequiredService<IAuthSessionService>();
        _notificationService = AppServices.Provider.GetRequiredService<INotificationService>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadLatestConversationAsync();
    }

    private async Task LoadLatestConversationAsync()
    {
        if (_authSessionService.CurrentUserId is null)
        {
            await Shell.Current.GoToAsync("//auth/login");
            return;
        }

        var conversations = await _chatGptService.GetConversationsAsync(
            _authSessionService.CurrentUserId,
            _authSessionService.CurrentTenantId);

        var latest = conversations.OrderByDescending(c => c.UpdatedAt ?? c.CreatedAt).FirstOrDefault();
        _conversationId = latest?.Id;
        if (_conversationId.HasValue)
        {
            var messages = await _chatGptService.GetConversationMessagesAsync(_conversationId.Value);
            MessageCollection.ItemsSource = messages;
        }
        else
        {
            MessageCollection.ItemsSource = new List<ChatGptMessage>();
        }
    }

    private async void OnSendClicked(object sender, EventArgs e)
    {
        var content = MessageEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(content))
        {
            return;
        }

        if (_authSessionService.CurrentUserId is null)
        {
            await Shell.Current.GoToAsync("//auth/login");
            return;
        }

        if (!_conversationId.HasValue)
        {
            var convo = await _chatGptService.CreateConversationAsync(
                _authSessionService.CurrentUserId,
                _authSessionService.CurrentTenantId,
                "New Conversation");
            _conversationId = convo.Id;
        }

        var userMessage = new ChatGptMessage
        {
            ConversationId = _conversationId.Value,
            Role = "user",
            Content = content,
            CreatedAt = DateTime.UtcNow
        };

        await _chatGptService.SaveMessageAsync(userMessage);

        var existingMessages = await _chatGptService.GetConversationMessagesAsync(_conversationId.Value);
        var history = existingMessages
            .Select(m => new ChatMessage { Role = m.Role, Content = m.Content })
            .ToList();

        var response = await _chatGptService.SendConversationMessageAsync(
            _authSessionService.CurrentUserId,
            _authSessionService.CurrentTenantId,
            history);

        var assistantMessage = new ChatGptMessage
        {
            ConversationId = _conversationId.Value,
            Role = "assistant",
            Content = response,
            CreatedAt = DateTime.UtcNow
        };

        await _chatGptService.SaveMessageAsync(assistantMessage);
        await _chatGptService.UpdateConversationTimestampAsync(_conversationId.Value);

        MessageEntry.Text = string.Empty;
        MessageCollection.ItemsSource = await _chatGptService.GetConversationMessagesAsync(_conversationId.Value);
    }
}

