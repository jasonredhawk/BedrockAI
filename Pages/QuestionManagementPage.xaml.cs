using BedrockAI.Data.Models;
using BedrockAI.Services.Auth;
using BedrockAI.Services.ChatGpt;
using BedrockAI.Services.Notification;

namespace BedrockAI.Pages;

public partial class QuestionManagementPage : ContentPage
{
    private readonly IQuestionService _questionService;
    private readonly IAuthSessionService _authSessionService;
    private readonly INotificationService _notificationService;

    public QuestionManagementPage()
    {
        InitializeComponent();
        _questionService = AppServices.Provider.GetRequiredService<IQuestionService>();
        _authSessionService = AppServices.Provider.GetRequiredService<IAuthSessionService>();
        _notificationService = AppServices.Provider.GetRequiredService<INotificationService>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadQuestionsAsync();
    }

    private async Task LoadQuestionsAsync()
    {
        QuestionCollection.ItemsSource = await _questionService.GetAllQuestionsAsync(_authSessionService.CurrentTenantId);
    }

    private async void OnAddQuestionClicked(object sender, EventArgs e)
    {
        var questionText = await DisplayPromptAsync("New Question", "Question text");
        if (string.IsNullOrWhiteSpace(questionText)) return;

        var description = await DisplayPromptAsync("New Question", "Description");
        var groups = await _questionService.GetAllGroupsAsync(_authSessionService.CurrentTenantId);
        int? selectedGroupId = null;

        if (groups.Any())
        {
            var groupNames = groups.Select(g => g.Name).ToArray();
            var selected = await DisplayActionSheet("Select group", "Cancel", null, groupNames);
            var group = groups.FirstOrDefault(g => g.Name == selected);
            selectedGroupId = group?.Id;
        }

        var question = new ChatGptQuestion
        {
            QuestionText = questionText,
            Description = description,
            GroupId = selectedGroupId,
            Order = 0
        };

        await _questionService.CreateQuestionAsync(question, _authSessionService.CurrentTenantId);
        await _notificationService.ShowSuccessAsync("Question added.");
        await LoadQuestionsAsync();
    }
}

